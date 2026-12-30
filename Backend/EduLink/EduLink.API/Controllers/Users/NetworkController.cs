using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Identity.Aggregates;
using EduLink.Domain.Profiles.Aggregates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Users;

[Route("api/network")]
[ApiController]
[Authorize]
public class NetworkController : ControllerBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IFollowService _followService;
    private readonly UserManager<User> _userManager;

    public NetworkController(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        IFollowService followService,
        UserManager<User> userManager)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _followService = followService;
        _userManager = userManager;
    }

    [HttpGet("projects/{userId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProjects(Guid userId, CancellationToken cancellationToken)
    {
        var projects = await _dbContext.ProfileProjects
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
        return Ok(projects);
    }

    [HttpPost("projects")]
    public async Task<IActionResult> AddProject([FromBody] CreateProjectRequest request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var project = new ProfileProject(userId, request.Title, request.Description, request.ProjectUrl, request.TechTags);
        await _dbContext.ProfileProjects.AddAsync(project, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(project);
    }

    [HttpDelete("projects/{projectId:guid}")]
    public async Task<IActionResult> DeleteProject(Guid projectId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var project = await _dbContext.ProfileProjects
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);

        if (project is null) return NotFound();
        if (project.UserId != userId) return Forbid();

        _dbContext.ProfileProjects.Remove(project);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpPost("endorsements/{profileUserId:guid}")]
    public async Task<IActionResult> EndorseSkill(
        Guid profileUserId,
        [FromBody] EndorseSkillRequest request,
        CancellationToken cancellationToken)
    {
        var endorserId = _currentUserService.GetUserId();
        var existing = await _dbContext.SkillEndorsements
            .FirstOrDefaultAsync(e =>
                e.ProfileUserId == profileUserId &&
                e.EndorserUserId == endorserId &&
                e.SkillName.ToLower() == request.SkillName.Trim().ToLower(),
                cancellationToken);

        if (existing is not null)
        {
            _dbContext.SkillEndorsements.Remove(existing);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Ok(new { endorsed = false });
        }

        var endorsement = new SkillEndorsement(profileUserId, endorserId, request.SkillName);
        await _dbContext.SkillEndorsements.AddAsync(endorsement, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { endorsed = true, endorsement });
    }

    [HttpGet("evidence/{userId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetVerifiedEvidence(Guid userId, CancellationToken cancellationToken)
    {
        var certificates = await _dbContext.Certificates.CountAsync(c => c.UserId == userId, cancellationToken);
        var badges = await _dbContext.Badges
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .Select(b => new { b.Type, b.Label, b.AwardedAt })
            .ToListAsync(cancellationToken);
        var reputation = await _dbContext.ReputationTransactions
            .Where(r => r.UserId == userId)
            .SumAsync(r => (int?)r.Points, cancellationToken) ?? 0;
        var endorsements = await _dbContext.SkillEndorsements
            .AsNoTracking()
            .Where(e => e.ProfileUserId == userId)
            .GroupBy(e => e.SkillName)
            .Select(g => new { Skill = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return Ok(new { userId, certificates, badges, reputation, endorsements });
    }

    [HttpGet("directory")]
    [AllowAnonymous]
    public async Task<IActionResult> SearchDirectory([FromQuery] string? q, CancellationToken cancellationToken)
    {
        // Admin profiles must NEVER be visible in the directory
        var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
        var adminIds = adminUsers.Select(a => a.Id).ToHashSet();

        var query = _dbContext.Users
            .AsNoTracking()
            .Where(u => u.IsActive && !adminIds.Contains(u.Id));

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(term));
        }

        var users = await query
            .OrderBy(u => u.FullName)
            .Take(100)
            .Select(u => new { u.Id, u.FullName, u.AvatarUrl, u.IsVerified })
            .ToListAsync(cancellationToken);

        var userIds = users.Select(u => u.Id).ToList();
        var profiles = await _dbContext.Profiles
            .AsNoTracking()
            .Where(p => userIds.Contains(p.UserId))
            .ToDictionaryAsync(p => p.UserId, cancellationToken);

        var instructorUsers = await _userManager.GetUsersInRoleAsync("Instructor");
        var instructorIds = instructorUsers.Select(i => i.Id).ToHashSet();

        var isAuthenticated = User.Identity?.IsAuthenticated == true;
        var currentUserId = isAuthenticated ? _currentUserService.GetUserId() : Guid.Empty;

        var results = new List<object>(users.Count);
        foreach (var u in users)
        {
            var profile = profiles.GetValueOrDefault(u.Id);
            var isPublic = profile?.IsPublic ?? true;
            var isSelf = isAuthenticated && u.Id == currentUserId;
            var followerCount = await _followService.GetFollowerCountAsync(u.Id, cancellationToken);
            var followingCount = await _followService.GetFollowingCountAsync(u.Id, cancellationToken);
            var isFollowing = isAuthenticated && !isSelf
                ? await _followService.IsFollowingAsync(currentUserId, u.Id, cancellationToken)
                : false;

            results.Add(new
            {
                id = u.Id,
                fullName = u.FullName,
                avatarUrl = u.AvatarUrl,
                isVerified = u.IsVerified,
                role = instructorIds.Contains(u.Id) ? "Instructor" : "Student",
                isPublic,
                headline = isPublic || isSelf ? profile?.Headline : null,
                location = isPublic || isSelf ? profile?.Location : null,
                followerCount,
                followingCount,
                isFollowing,
                isSelf
            });
        }

        return Ok(results);
    }

    [HttpGet("messages/{otherUserId:guid}")]
    public async Task<IActionResult> GetConversation(Guid otherUserId, CancellationToken cancellationToken)
    {
        var me = _currentUserService.GetUserId();
        var messages = await _dbContext.DirectMessages
            .AsNoTracking()
            .Where(m =>
                (m.SenderId == me && m.RecipientId == otherUserId) ||
                (m.SenderId == otherUserId && m.RecipientId == me))
            .OrderBy(m => m.SentAt)
            .ToListAsync(cancellationToken);

        return Ok(messages);
    }

    [HttpPost("messages")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request, CancellationToken cancellationToken)
    {
        var me = _currentUserService.GetUserId();
        var msg = new DirectMessage(me, request.RecipientId, request.Body);
        await _dbContext.DirectMessages.AddAsync(msg, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(msg);
    }

    public sealed record CreateProjectRequest(string Title, string Description, string? ProjectUrl, string? TechTags);
    public sealed record EndorseSkillRequest(string SkillName);
    public sealed record SendMessageRequest(Guid RecipientId, string Body);
}
