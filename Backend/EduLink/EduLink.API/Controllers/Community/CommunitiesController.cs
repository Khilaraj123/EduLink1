using System.Text.RegularExpressions;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Community.Aggregates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Community;

[Route("api/communities")]
[ApiController]
[Authorize]
public sealed class CommunitiesController : ControllerBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public CommunitiesController(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public sealed record CreateCommunityRequest(string Name, string Description = "", bool IsPublic = true);
    public sealed record UpdateCommunityRequest(string Name, string Description = "", bool IsPublic = true);
    public sealed record UpdateMemberRoleRequest(CommunityRole Role);
    public sealed record CreateCommunityPostRequest(string Title, string Content, IReadOnlyCollection<string>? Tags = null);

    private static string Slugify(string name)
    {
        var slug = Regex.Replace(name.Trim().ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
        return string.IsNullOrWhiteSpace(slug) ? $"community-{Guid.NewGuid():N}"[..16] : slug;
    }

    private async Task<CommunityMember?> GetMembershipAsync(
        Guid communityId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.CommunityMembers
            .FirstOrDefaultAsync(m => m.CommunityId == communityId && m.UserId == userId, cancellationToken);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var myMemberships = await _dbContext.CommunityMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .ToDictionaryAsync(m => m.CommunityId, m => m.Role, cancellationToken);

        var joinedIds = myMemberships.Keys.ToList();

        var communities = await _dbContext.Communities
            .AsNoTracking()
            .Where(c => c.IsPublic || joinedIds.Contains(c.Id))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        var communityIds = communities.Select(c => c.Id).ToList();

        var memberCounts = communityIds.Count > 0
            ? await _dbContext.CommunityMembers
                .AsNoTracking()
                .Where(m => communityIds.Contains(m.CommunityId))
                .GroupBy(m => m.CommunityId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken)
            : new Dictionary<Guid, int>();

        var postCounts = communityIds.Count > 0
            ? await _dbContext.Questions
                .AsNoTracking()
                .Where(q => q.Scope == "Community" && q.ScopeId != null && communityIds.Contains(q.ScopeId.Value))
                .GroupBy(q => q.ScopeId!.Value)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken)
            : new Dictionary<Guid, int>();

        var result = communities.Select(c =>
        {
            var isMember = myMemberships.TryGetValue(c.Id, out var role);
            return new
            {
                id = c.Id,
                name = c.Name,
                slug = c.Slug,
                description = c.Description,
                isPublic = c.IsPublic,
                createdById = c.CreatedById,
                memberCount = memberCounts.GetValueOrDefault(c.Id, 0),
                postCount = postCounts.GetValueOrDefault(c.Id, 0),
                isMember,
                myRole = isMember ? role.ToString() : null,
                createdAt = DateTime.SpecifyKind(c.CreatedAt, DateTimeKind.Utc)
            };
        });

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var community = await _dbContext.Communities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (community is null)
            return NotFound(new { message = "Community not found." });

        var membership = await GetMembershipAsync(id, userId, cancellationToken);
        if (!community.IsPublic && membership is null)
            return Forbid();

        var memberCount = await _dbContext.CommunityMembers
            .CountAsync(m => m.CommunityId == id, cancellationToken);
        var postCount = await _dbContext.Questions
            .CountAsync(q => q.Scope == "Community" && q.ScopeId == id, cancellationToken);

        return Ok(new
        {
            id = community.Id,
            name = community.Name,
            slug = community.Slug,
            description = community.Description,
            isPublic = community.IsPublic,
            createdById = community.CreatedById,
            memberCount,
            postCount,
            isMember = membership is not null,
            myRole = membership?.Role.ToString(),
            createdAt = DateTime.SpecifyKind(community.CreatedAt, DateTimeKind.Utc)
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateCommunityRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return BadRequest(new { message = "Community name is required." });

        var userId = _currentUserService.GetUserId();
        var baseSlug = Slugify(request.Name);
        var slug = baseSlug;
        var suffix = 1;
        while (await _dbContext.Communities.AnyAsync(c => c.Slug == slug, cancellationToken))
        {
            slug = $"{baseSlug}-{suffix++}";
        }

        var community = new CommunityGroup(request.Name, slug, request.Description, userId, request.IsPublic);
        var creatorMember = new CommunityMember(community.Id, userId, CommunityRole.Admin);

        await _dbContext.Communities.AddAsync(community, cancellationToken);
        await _dbContext.CommunityMembers.AddAsync(creatorMember, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Created($"/api/communities/{community.Id}", new
        {
            id = community.Id,
            name = community.Name,
            slug = community.Slug,
            description = community.Description,
            isPublic = community.IsPublic,
            createdById = community.CreatedById,
            memberCount = 1,
            postCount = 0,
            isMember = true,
            myRole = CommunityRole.Admin.ToString(),
            createdAt = DateTime.SpecifyKind(community.CreatedAt, DateTimeKind.Utc)
        });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateCommunityRequest request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var community = await _dbContext.Communities.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (community is null)
            return NotFound(new { message = "Community not found." });

        // Context-based authorization: ONLY Admin of THIS community
        var membership = await GetMembershipAsync(id, userId, cancellationToken);
        if (membership is null || membership.Role != CommunityRole.Admin)
            return Forbid();

        community.UpdateDetails(request.Name, request.Description, request.IsPublic);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            id = community.Id,
            name = community.Name,
            slug = community.Slug,
            description = community.Description,
            isPublic = community.IsPublic,
            myRole = membership.Role.ToString()
        });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var community = await _dbContext.Communities.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (community is null)
            return NotFound(new { message = "Community not found." });

        // Context-based authorization: ONLY Admin of THIS community
        var membership = await GetMembershipAsync(id, userId, cancellationToken);
        if (membership is null || membership.Role != CommunityRole.Admin)
            return Forbid();

        var posts = await _dbContext.Questions
            .Where(q => q.Scope == "Community" && q.ScopeId == id)
            .ToListAsync(cancellationToken);
        if (posts.Count > 0)
            _dbContext.Questions.RemoveRange(posts);

        _dbContext.Communities.Remove(community);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/join")]
    public async Task<IActionResult> JoinAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var community = await _dbContext.Communities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (community is null)
            return NotFound(new { message = "Community not found." });

        var existing = await GetMembershipAsync(id, userId, cancellationToken);
        if (existing is not null)
            return Ok(new { isMember = true, myRole = existing.Role.ToString() });

        var member = new CommunityMember(id, userId, CommunityRole.Member);
        await _dbContext.CommunityMembers.AddAsync(member, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { isMember = true, myRole = member.Role.ToString() });
    }

    [HttpPost("{id:guid}/leave")]
    public async Task<IActionResult> LeaveAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var membership = await GetMembershipAsync(id, userId, cancellationToken);
        if (membership is null)
            return NotFound(new { message = "You are not a member of this community." });

        if (membership.Role == CommunityRole.Admin)
        {
            var otherAdmins = await _dbContext.CommunityMembers
                .AnyAsync(m => m.CommunityId == id && m.UserId != userId && m.Role == CommunityRole.Admin, cancellationToken);
            var totalMembers = await _dbContext.CommunityMembers
                .CountAsync(m => m.CommunityId == id, cancellationToken);

            if (!otherAdmins && totalMembers > 1)
                return BadRequest(new { message = "Promote another member to Admin before leaving this community." });
        }

        _dbContext.CommunityMembers.Remove(membership);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/members")]
    public async Task<IActionResult> GetMembersAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var community = await _dbContext.Communities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (community is null)
            return NotFound(new { message = "Community not found." });

        var myMembership = await GetMembershipAsync(id, userId, cancellationToken);
        if (!community.IsPublic && myMembership is null)
            return Forbid();

        var members = await _dbContext.CommunityMembers
            .AsNoTracking()
            .Where(m => m.CommunityId == id)
            .Join(
                _dbContext.Users.AsNoTracking(),
                m => m.UserId,
                u => u.Id,
                (m, u) => new
                {
                    userId = m.UserId,
                    fullName = u.FullName,
                    avatarUrl = u.AvatarUrl,
                    role = m.Role.ToString(),
                    joinedAt = DateTime.SpecifyKind(m.JoinedAt, DateTimeKind.Utc)
                })
            .OrderByDescending(x => x.role == "Admin")
            .ThenByDescending(x => x.role == "Moderator")
            .ThenBy(x => x.fullName)
            .ToListAsync(cancellationToken);

        return Ok(members);
    }

    [HttpPut("{id:guid}/members/{targetUserId:guid}/role")]
    public async Task<IActionResult> UpdateMemberRoleAsync(
        Guid id,
        Guid targetUserId,
        [FromBody] UpdateMemberRoleRequest request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        // Context-based authorization: ONLY Admin of THIS community can change roles
        var actor = await GetMembershipAsync(id, userId, cancellationToken);
        if (actor is null || actor.Role != CommunityRole.Admin)
            return Forbid();

        var target = await GetMembershipAsync(id, targetUserId, cancellationToken);
        if (target is null)
            return NotFound(new { message = "Target user is not a member of this community." });

        if (target.Role == CommunityRole.Admin && request.Role != CommunityRole.Admin)
        {
            var otherAdmins = await _dbContext.CommunityMembers
                .AnyAsync(m => m.CommunityId == id && m.UserId != targetUserId && m.Role == CommunityRole.Admin, cancellationToken);
            if (!otherAdmins)
                return BadRequest(new { message = "Cannot demote the sole Admin of this community." });
        }

        target.SetRole(request.Role);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { userId = target.UserId, role = target.Role.ToString() });
    }

    [HttpDelete("{id:guid}/members/{targetUserId:guid}")]
    public async Task<IActionResult> RemoveMemberAsync(
        Guid id,
        Guid targetUserId,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();

        var actor = await GetMembershipAsync(id, userId, cancellationToken);
        if (actor is null)
            return Forbid();

        var target = await GetMembershipAsync(id, targetUserId, cancellationToken);
        if (target is null)
            return NotFound(new { message = "Member not found." });

        // Context-based authorization inside THIS community:
        // - Admin can remove any member (except sole Admin)
        // - Moderator can remove regular Members ONLY (cannot remove Admins or other Moderators)
        // - Regular Member cannot remove anyone else
        if (actor.Role == CommunityRole.Admin)
        {
            if (target.Role == CommunityRole.Admin)
            {
                var otherAdmins = await _dbContext.CommunityMembers
                    .AnyAsync(m => m.CommunityId == id && m.UserId != targetUserId && m.Role == CommunityRole.Admin, cancellationToken);
                if (!otherAdmins)
                    return BadRequest(new { message = "Cannot remove the sole Admin." });
            }
        }
        else if (actor.Role == CommunityRole.Moderator)
        {
            if (target.Role != CommunityRole.Member)
                return Forbid();
        }
        else
        {
            return Forbid();
        }

        _dbContext.CommunityMembers.Remove(target);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:guid}/posts")]
    public async Task<IActionResult> GetPostsAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var community = await _dbContext.Communities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (community is null)
            return NotFound(new { message = "Community not found." });

        var myMembership = await GetMembershipAsync(id, userId, cancellationToken);
        if (!community.IsPublic && myMembership is null)
            return Forbid();

        var posts = await _dbContext.Questions
            .AsNoTracking()
            .Include(q => q.Answers)
            .Where(q => q.Scope == "Community" && q.ScopeId == id)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync(cancellationToken);

        var authorIds = posts.Select(p => p.AuthorId).Distinct().ToList();
        var postIds = posts.Select(p => p.Id).ToList();

        var authorNames = authorIds.Count > 0
            ? await _dbContext.Users
                .AsNoTracking()
                .Where(u => authorIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken)
            : new Dictionary<Guid, string>();

        var authorRoles = authorIds.Count > 0
            ? await _dbContext.CommunityMembers
                .AsNoTracking()
                .Where(m => m.CommunityId == id && authorIds.Contains(m.UserId))
                .ToDictionaryAsync(m => m.UserId, m => m.Role.ToString(), cancellationToken)
            : new Dictionary<Guid, string>();

        var imagesByPost = postIds.Count > 0
            ? (await _dbContext.FileAttachments
                .AsNoTracking()
                .Where(f => f.QuestionId != null && postIds.Contains(f.QuestionId.Value))
                .OrderBy(f => f.CreatedAt)
                .Select(f => new { PostId = f.QuestionId!.Value, f.FileUrl })
                .ToListAsync(cancellationToken))
                .GroupBy(x => x.PostId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.FileUrl).ToList())
            : new Dictionary<Guid, List<string>>();

        var result = posts.Select(p => new
        {
            id = p.Id,
            communityId = id,
            authorId = p.AuthorId,
            authorName = authorNames.GetValueOrDefault(p.AuthorId, "Member"),
            authorRole = authorRoles.GetValueOrDefault(p.AuthorId, "Member"),
            title = p.Title,
            body = p.Body,
            tags = p.Tags,
            upvoteCount = p.UpVoteCount,
            answerCount = p.Answers.Count,
            isAnswered = p.IsAnswered,
            images = imagesByPost.GetValueOrDefault(p.Id, new List<string>()),
            createdAt = DateTime.SpecifyKind(p.CreatedAt, DateTimeKind.Utc)
        });

        return Ok(result);
    }

    [HttpPost("{id:guid}/posts")]
    public async Task<IActionResult> CreatePostAsync(
        Guid id,
        [FromBody] CreateCommunityPostRequest request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var community = await _dbContext.Communities
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        if (community is null)
            return NotFound(new { message = "Community not found." });

        // Must be a member of THIS community to post in it
        var membership = await GetMembershipAsync(id, userId, cancellationToken);
        if (membership is null)
            return Forbid();

        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
            return BadRequest(new { message = "Title and content are required." });

        var question = new Question(userId, request.Title.Trim(), request.Content.Trim(), "Community", id);
        if (request.Tags is not null)
        {
            foreach (var tag in request.Tags.Where(t => !string.IsNullOrWhiteSpace(t)).Select(t => t.Trim().ToLowerInvariant()).Distinct())
                question.AddTag(tag);
        }

        await _dbContext.Questions.AddAsync(question, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Created($"/api/communities/{id}/posts/{question.Id}", new
        {
            id = question.Id,
            communityId = id,
            authorId = question.AuthorId,
            title = question.Title,
            body = question.Body,
            tags = question.Tags,
            scope = question.Scope,
            scopeId = question.ScopeId,
            createdAt = DateTime.SpecifyKind(question.CreatedAt, DateTimeKind.Utc)
        });
    }

    [HttpDelete("{id:guid}/posts/{postId:guid}")]
    public async Task<IActionResult> DeletePostAsync(
        Guid id,
        Guid postId,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var post = await _dbContext.Questions
            .FirstOrDefaultAsync(q => q.Id == postId && q.Scope == "Community" && q.ScopeId == id, cancellationToken);
        if (post is null)
            return NotFound(new { message = "Post not found in this community." });

        // Author can always delete their own post
        if (post.AuthorId != userId)
        {
            var actor = await GetMembershipAsync(id, userId, cancellationToken);
            if (actor is null)
                return Forbid();

            if (actor.Role == CommunityRole.Admin)
            {
                // Allowed: Admin of THIS community can delete any post inside it
            }
            else if (actor.Role == CommunityRole.Moderator)
            {
                // Moderator can only delete regular Member posts (not Admin or other Mod posts)
                var authorMembership = await GetMembershipAsync(id, post.AuthorId, cancellationToken);
                if (authorMembership is not null && authorMembership.Role != CommunityRole.Member)
                    return Forbid();
            }
            else
            {
                return Forbid();
            }
        }

        _dbContext.Questions.Remove(post);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
