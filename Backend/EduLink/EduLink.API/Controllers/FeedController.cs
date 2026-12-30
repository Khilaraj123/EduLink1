using System.Text;
using System.Text.Json;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers;

[Route("api/feed")]
[ApiController]
[Authorize]
public sealed class FeedController : ControllerBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFollowService _followService;

    public FeedController(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IFollowService followService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _followService = followService;
    }

    public sealed record FeedCursor(DateTime T, Guid Id);

    public sealed record FeedCounts(int All, int Questions, int Courses, int Classrooms);

    public sealed record FeedItemDto(
        string Id,
        string Type,
        DateTime CreatedAt,
        object Data);

    public sealed record FeedPageResponse(
        IReadOnlyList<FeedItemDto> Items,
        string? NextCursor,
        bool HasMore,
        FeedCounts Counts);

    private static string EncodeCursor(DateTime createdAt, Guid id)
    {
        var json = JsonSerializer.Serialize(new FeedCursor(createdAt.ToUniversalTime(), id));
        var bytes = Encoding.UTF8.GetBytes(json);
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static FeedCursor? DecodeCursor(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor)) return null;
        try
        {
            var normalized = cursor.Replace('-', '+').Replace('_', '/');
            while (normalized.Length % 4 != 0) normalized += '=';
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(normalized));
            var parsed = JsonSerializer.Deserialize<FeedCursor>(json);
            if (parsed is null || parsed.Id == Guid.Empty) return null;
            return parsed with { T = DateTime.SpecifyKind(parsed.T, DateTimeKind.Utc) };
        }
        catch
        {
            return null;
        }
    }

    private sealed record CandidateRow(string Type, Guid EntityId, DateTime CreatedAt);

    [HttpGet]
    public async Task<ActionResult<FeedPageResponse>> GetFeedAsync(
        [FromQuery] string? cursor = null,
        [FromQuery] int limit = 10,
        [FromQuery] string tab = "all",
        CancellationToken cancellationToken = default)
    {
        var pageSize = Math.Clamp(limit, 1, 50);
        var normalizedTab = string.IsNullOrWhiteSpace(tab) ? "all" : tab.Trim().ToLowerInvariant();
        var decoded = DecodeCursor(cursor);

        var userId = _currentUserService.GetUserId();
        var isAdmin = User.IsInRole("Admin");
        var isInstructor = User.IsInRole("Instructor");

        // Private profile owners whose content is visible only to self or mutual friends
        var privateOwnerIds = await _dbContext.Profiles
            .AsNoTracking()
            .Where(p => !p.IsPublic && p.UserId != userId)
            .Select(p => p.UserId)
            .ToListAsync(cancellationToken);

        var hiddenOwnerIds = new HashSet<Guid>();
        foreach (var ownerId in privateOwnerIds)
        {
            var viewerFollows = await _followService.IsFollowingAsync(userId, ownerId, cancellationToken);
            var ownerFollows = viewerFollows && await _followService.IsFollowingAsync(ownerId, userId, cancellationToken);
            if (!ownerFollows)
                hiddenOwnerIds.Add(ownerId);
        }

        // Build visibility-scoped base queries
        var coursesQuery = _dbContext.Courses.AsNoTracking();
        if (!isAdmin)
        {
            coursesQuery = isInstructor
                ? coursesQuery.Where(c => c.Status == CourseStatus.Published || c.InstructorId == userId)
                : coursesQuery.Where(c => c.Status == CourseStatus.Published);
        }
        if (hiddenOwnerIds.Count > 0)
            coursesQuery = coursesQuery.Where(c => !hiddenOwnerIds.Contains(c.InstructorId));

        var joinedClassroomIds = await _dbContext.ClassroomMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .Select(m => m.ClassroomId)
            .ToListAsync(cancellationToken);

        var classroomsQuery = _dbContext.Classrooms
            .AsNoTracking()
            .Where(c => c.InstructorId == userId || joinedClassroomIds.Contains(c.Id));

        var myCommunityIds = await _dbContext.CommunityMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .Select(m => m.CommunityId)
            .ToListAsync(cancellationToken);

        var visibleCommunities = await _dbContext.Communities
            .AsNoTracking()
            .Where(c => c.IsPublic || myCommunityIds.Contains(c.Id))
            .Select(c => new { c.Id, c.Name, c.Slug })
            .ToListAsync(cancellationToken);

        var visibleCommunityIds = visibleCommunities.Select(c => c.Id).ToList();
        var communityMap = visibleCommunities.ToDictionary(c => c.Id);

        var communityPostsQuery = _dbContext.Questions
            .AsNoTracking()
            .Where(q => q.Scope == "Community" && q.ScopeId != null && visibleCommunityIds.Contains(q.ScopeId.Value));

        var questionsQuery = _dbContext.Questions
            .AsNoTracking()
            .Where(q => q.Scope != "Community" && q.ScopeId == null);
        if (hiddenOwnerIds.Count > 0)
            questionsQuery = questionsQuery.Where(q => !hiddenOwnerIds.Contains(q.AuthorId));

        // Counts across all visible tabs
        var coursesCount = await coursesQuery.CountAsync(cancellationToken);
        var classroomsCount = await classroomsQuery.CountAsync(cancellationToken);
        var questionsCount = await questionsQuery.CountAsync(cancellationToken);
        var communityPostsCount = await communityPostsQuery.CountAsync(cancellationToken);
        var counts = new FeedCounts(
            All: coursesCount + classroomsCount + questionsCount + communityPostsCount,
            Questions: questionsCount + communityPostsCount,
            Courses: coursesCount,
            Classrooms: classroomsCount);

        var includeQuestions = normalizedTab is "all" or "questions";
        var includeCommunityPosts = normalizedTab is "all" or "questions";
        var includeCourses = normalizedTab is "all" or "courses";
        var includeClassrooms = normalizedTab is "all" or "classrooms" or "courses";

        // Keyset predicate applied per source, fetching pageSize + 1 from each so merging is exact
        var takePerSource = pageSize + 1;
        var candidates = new List<CandidateRow>();

        if (includeCommunityPosts && visibleCommunityIds.Count > 0)
        {
            var q = communityPostsQuery;
            if (decoded is not null)
            {
                var ct = decoded.T;
                var cid = decoded.Id;
                q = q.Where(x => x.CreatedAt < ct || (x.CreatedAt == ct && x.Id.CompareTo(cid) < 0));
            }
            var rows = await q
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(takePerSource)
                .Select(x => new CandidateRow("community_post", x.Id, x.CreatedAt))
                .ToListAsync(cancellationToken);
            candidates.AddRange(rows);
        }

        if (includeQuestions)
        {
            var q = questionsQuery;
            if (decoded is not null)
            {
                var ct = decoded.T;
                var cid = decoded.Id;
                q = q.Where(x => x.CreatedAt < ct || (x.CreatedAt == ct && x.Id.CompareTo(cid) < 0));
            }
            var rows = await q
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(takePerSource)
                .Select(x => new CandidateRow("question", x.Id, x.CreatedAt))
                .ToListAsync(cancellationToken);
            candidates.AddRange(rows);
        }

        if (includeCourses)
        {
            var q = coursesQuery;
            if (decoded is not null)
            {
                var ct = decoded.T;
                var cid = decoded.Id;
                q = q.Where(x => x.CreatedAt < ct || (x.CreatedAt == ct && x.Id.CompareTo(cid) < 0));
            }
            var rows = await q
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(takePerSource)
                .Select(x => new CandidateRow("course", x.Id, x.CreatedAt))
                .ToListAsync(cancellationToken);
            candidates.AddRange(rows);
        }

        if (includeClassrooms)
        {
            var q = classroomsQuery;
            if (decoded is not null)
            {
                var ct = decoded.T;
                var cid = decoded.Id;
                q = q.Where(x => x.CreatedAt < ct || (x.CreatedAt == ct && x.Id.CompareTo(cid) < 0));
            }
            var rows = await q
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(takePerSource)
                .Select(x => new CandidateRow("classroom", x.Id, x.CreatedAt))
                .ToListAsync(cancellationToken);
            candidates.AddRange(rows);
        }

        var ordered = candidates
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.EntityId)
            .ToList();

        var hasMore = ordered.Count > pageSize;
        var pageRows = ordered.Take(pageSize).ToList();

        string? nextCursor = null;
        if (hasMore && pageRows.Count > 0)
        {
            var last = pageRows[^1];
            nextCursor = EncodeCursor(last.CreatedAt, last.EntityId);
        }

        // Hydrate only the entities in this page
        var questionIds = pageRows
            .Where(r => r.Type is "question" or "community_post")
            .Select(r => r.EntityId)
            .ToList();
        var courseIds = pageRows.Where(r => r.Type == "course").Select(r => r.EntityId).ToList();
        var classroomIds = pageRows.Where(r => r.Type == "classroom").Select(r => r.EntityId).ToList();

        var questions = questionIds.Count > 0
            ? await _dbContext.Questions
                .AsNoTracking()
                .Include(q => q.Answers)
                .Where(q => questionIds.Contains(q.Id))
                .ToDictionaryAsync(q => q.Id, cancellationToken)
            : new Dictionary<Guid, Domain.Community.Aggregates.Question>();

        var courses = courseIds.Count > 0
            ? await _dbContext.Courses
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, cancellationToken)
            : new Dictionary<Guid, Domain.Learning.Aggregates.Course>();

        var classrooms = classroomIds.Count > 0
            ? await _dbContext.Classrooms
                .AsNoTracking()
                .Where(c => classroomIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, cancellationToken)
            : new Dictionary<Guid, Domain.Classrooms.Aggregates.Classroom>();

        var memberCounts = classroomIds.Count > 0
            ? await _dbContext.ClassroomMembers
                .AsNoTracking()
                .Where(m => classroomIds.Contains(m.ClassroomId))
                .GroupBy(m => m.ClassroomId)
                .Select(g => new { ClassroomId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ClassroomId, x => x.Count, cancellationToken)
            : new Dictionary<Guid, int>();

        var questionImages = questionIds.Count > 0
            ? (await _dbContext.FileAttachments
                .AsNoTracking()
                .Where(f => f.QuestionId != null && questionIds.Contains(f.QuestionId.Value))
                .OrderBy(f => f.CreatedAt)
                .Select(f => new { QuestionId = f.QuestionId!.Value, f.FileUrl })
                .ToListAsync(cancellationToken))
                .GroupBy(x => x.QuestionId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.FileUrl).ToList())
            : new Dictionary<Guid, List<string>>();

        var userIds = questions.Values.Select(q => q.AuthorId)
            .Concat(courses.Values.Select(c => c.InstructorId))
            .Concat(classrooms.Values.Select(c => c.InstructorId))
            .Distinct()
            .ToList();

        var userNames = userIds.Count > 0
            ? await _dbContext.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, u.FullName })
                .ToDictionaryAsync(x => x.Id, x => x.FullName, cancellationToken)
            : new Dictionary<Guid, string>();

        var items = new List<FeedItemDto>(pageRows.Count);
        foreach (var row in pageRows)
        {
            if (row.Type == "community_post" && questions.TryGetValue(row.EntityId, out var cp) && cp.ScopeId.HasValue && communityMap.TryGetValue(cp.ScopeId.Value, out var comm))
            {
                items.Add(new FeedItemDto(
                    Id: $"community_post-{cp.Id}",
                    Type: "community_post",
                    CreatedAt: DateTime.SpecifyKind(cp.CreatedAt, DateTimeKind.Utc),
                    Data: new
                    {
                        id = cp.Id,
                        communityId = comm.Id,
                        communityName = comm.Name,
                        communitySlug = comm.Slug,
                        authorId = cp.AuthorId,
                        authorName = userNames.GetValueOrDefault(cp.AuthorId, "Member"),
                        title = cp.Title,
                        body = cp.Body,
                        tags = cp.Tags,
                        upvoteCount = cp.UpVoteCount,
                        answerCount = cp.Answers.Count,
                        isAnswered = cp.IsAnswered,
                        images = questionImages.GetValueOrDefault(cp.Id, new List<string>()),
                        createdAt = DateTime.SpecifyKind(cp.CreatedAt, DateTimeKind.Utc)
                    }));
            }
            else if (row.Type == "question" && questions.TryGetValue(row.EntityId, out var q))
            {
                items.Add(new FeedItemDto(
                    Id: $"question-{q.Id}",
                    Type: "question",
                    CreatedAt: DateTime.SpecifyKind(q.CreatedAt, DateTimeKind.Utc),
                    Data: new
                    {
                        id = q.Id,
                        authorId = q.AuthorId,
                        authorName = userNames.GetValueOrDefault(q.AuthorId, "Community Member"),
                        title = q.Title,
                        body = q.Body,
                        tags = q.Tags,
                        upvoteCount = q.UpVoteCount,
                        downvoteCount = q.DownVoteCount,
                        answerCount = q.Answers.Count,
                        isAnswered = q.IsAnswered,
                        images = questionImages.GetValueOrDefault(q.Id, new List<string>()),
                        createdAt = DateTime.SpecifyKind(q.CreatedAt, DateTimeKind.Utc)
                    }));
            }
            else if (row.Type == "course" && courses.TryGetValue(row.EntityId, out var c))
            {
                items.Add(new FeedItemDto(
                    Id: $"course-{c.Id}",
                    Type: "course",
                    CreatedAt: DateTime.SpecifyKind(c.CreatedAt, DateTimeKind.Utc),
                    Data: new
                    {
                        id = c.Id,
                        instructorId = c.InstructorId,
                        instructorName = userNames.GetValueOrDefault(c.InstructorId, "Instructor"),
                        title = c.Title,
                        description = c.Description,
                        thumbnailUrl = c.ThumbnailUrl,
                        price = c.Price.Amount,
                        currency = c.Price.Currency,
                        level = c.Level.ToString(),
                        status = c.Status.ToString(),
                        createdAt = DateTime.SpecifyKind(c.CreatedAt, DateTimeKind.Utc)
                    }));
            }
            else if (row.Type == "classroom" && classrooms.TryGetValue(row.EntityId, out var cl))
            {
                items.Add(new FeedItemDto(
                    Id: $"classroom-{cl.Id}",
                    Type: "classroom",
                    CreatedAt: DateTime.SpecifyKind(cl.CreatedAt, DateTimeKind.Utc),
                    Data: new
                    {
                        id = cl.Id,
                        instructorId = cl.InstructorId,
                        instructorName = userNames.GetValueOrDefault(cl.InstructorId, "Instructor"),
                        name = cl.Name,
                        description = cl.Description,
                        inviteCode = cl.InviteCode,
                        memberCount = memberCounts.GetValueOrDefault(cl.Id, 0),
                        createdAt = DateTime.SpecifyKind(cl.CreatedAt, DateTimeKind.Utc)
                    }));
            }
        }

        return Ok(new FeedPageResponse(items, nextCursor, hasMore, counts));
    }
}
