using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Profiles.Aggregates;
using Microsoft.AspNetCore.Authorization;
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

    public NetworkController(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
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
        var query = _dbContext.Users.AsNoTracking().Where(u => u.IsActive);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim().ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(term) || (u.Email != null && u.Email.ToLower().Contains(term)));
        }

        var users = await query
            .OrderBy(u => u.FullName)
            .Take(50)
            .Select(u => new { u.Id, u.FullName, u.Email, u.AvatarUrl, u.IsVerified })
            .ToListAsync(cancellationToken);

        return Ok(users);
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
