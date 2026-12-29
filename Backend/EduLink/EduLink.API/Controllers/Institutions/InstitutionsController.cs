using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services.User;
using EduLink.Domain.Institutions.Aggregrates;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduLink.API.Controllers.Institutions;

[Route("api/institutions")]
[ApiController]
[Authorize]
public class InstitutionsController : ControllerBase
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public InstitutionsController(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyInstitutions(CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var memberInstIds = await _dbContext.InstitutionMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .Select(m => m.InstitutionId)
            .ToListAsync(cancellationToken);

        var institutions = await _dbContext.Institutions
            .AsNoTracking()
            .Where(i => i.AdminUserId == userId || memberInstIds.Contains(i.Id))
            .OrderBy(i => i.Name)
            .ToListAsync(cancellationToken);

        return Ok(institutions);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateInstitutionRequest request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var institution = new Institution(request.Name, request.Domain, userId, request.Plan, request.LogoUrl);
        await _dbContext.Institutions.AddAsync(institution, cancellationToken);
        await _dbContext.InstitutionMembers.AddAsync(
            new InstitutionMember(institution.Id, userId, InstitutionRole.InstitutionAdmin),
            cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = institution.Id }, institution);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var inst = await _dbContext.Institutions
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

        if (inst is null)
            return NotFound(new { message = $"Institution {id} not found." });

        if (!await IsMemberOrAdminAsync(id, cancellationToken))
            return Forbid();

        return Ok(inst);
    }

    [HttpGet("{id:guid}/members")]
    public async Task<IActionResult> GetMembers(Guid id, CancellationToken cancellationToken)
    {
        if (!await IsMemberOrAdminAsync(id, cancellationToken))
            return Forbid();

        var members = await _dbContext.InstitutionMembers
            .AsNoTracking()
            .Where(m => m.InstitutionId == id)
            .Join(_dbContext.Users.AsNoTracking(),
                m => m.UserId,
                u => u.Id,
                (m, u) => new
                {
                    m.Id,
                    m.UserId,
                    u.FullName,
                    u.Email,
                    Role = m.Role.ToString(),
                    m.JoinedAt
                })
            .OrderBy(x => x.FullName)
            .ToListAsync(cancellationToken);

        return Ok(members);
    }

    [HttpPost("{id:guid}/members")]
    public async Task<IActionResult> AddMember(
        Guid id,
        [FromBody] AddMemberRequest request,
        CancellationToken cancellationToken)
    {
        if (!await IsInstitutionAdminAsync(id, cancellationToken))
            return Forbid();

        var exists = await _dbContext.InstitutionMembers
            .AnyAsync(m => m.InstitutionId == id && m.UserId == request.UserId, cancellationToken);
        if (exists)
            return Conflict(new { message = "User is already a member of this institution." });

        var member = new InstitutionMember(id, request.UserId, request.Role);
        await _dbContext.InstitutionMembers.AddAsync(member, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(member);
    }

    [HttpPost("{id:guid}/members/bulk")]
    public async Task<IActionResult> BulkAddMembersByEmail(
        Guid id,
        [FromBody] BulkAddMembersRequest request,
        CancellationToken cancellationToken)
    {
        if (!await IsInstitutionAdminAsync(id, cancellationToken))
            return Forbid();

        var emails = request.Emails
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Select(e => e.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Email != null && emails.Contains(u.Email.ToLower()))
            .Select(u => new { u.Id, Email = u.Email!.ToLower() })
            .ToListAsync(cancellationToken);

        var existingUserIds = await _dbContext.InstitutionMembers
            .AsNoTracking()
            .Where(m => m.InstitutionId == id)
            .Select(m => m.UserId)
            .ToListAsync(cancellationToken);

        var added = 0;
        var skipped = 0;
        var notFound = emails.Except(users.Select(u => u.Email)).ToList();

        foreach (var user in users)
        {
            if (existingUserIds.Contains(user.Id))
            {
                skipped++;
                continue;
            }
            await _dbContext.InstitutionMembers.AddAsync(
                new InstitutionMember(id, user.Id, request.Role), cancellationToken);
            added++;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { added, skipped, notFound });
    }

    [HttpGet("{id:guid}/cohorts")]
    public async Task<IActionResult> GetCohorts(Guid id, CancellationToken cancellationToken)
    {
        if (!await IsMemberOrAdminAsync(id, cancellationToken))
            return Forbid();

        var cohorts = await _dbContext.Cohorts
            .AsNoTracking()
            .Where(c => c.InstitutionId == id)
            .Select(c => new
            {
                c.Id,
                c.Name,
                c.Description,
                MemberCount = c.Members.Count,
                c.CreatedAt
            })
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return Ok(cohorts);
    }

    [HttpPost("{id:guid}/cohorts")]
    public async Task<IActionResult> CreateCohort(
        Guid id,
        [FromBody] CreateCohortRequest request,
        CancellationToken cancellationToken)
    {
        if (!await IsInstitutionAdminAsync(id, cancellationToken))
            return Forbid();

        var cohort = new Cohort(id, request.Name, request.Description);
        await _dbContext.Cohorts.AddAsync(cohort, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { cohort.Id, cohort.Name, cohort.Description, MemberCount = 0 });
    }

    [HttpGet("{id:guid}/analytics")]
    public async Task<IActionResult> GetAnalytics(Guid id, CancellationToken cancellationToken)
    {
        if (!await IsInstitutionAdminAsync(id, cancellationToken))
            return Forbid();

        var memberIds = await _dbContext.InstitutionMembers
            .AsNoTracking()
            .Where(m => m.InstitutionId == id)
            .Select(m => m.UserId)
            .ToListAsync(cancellationToken);

        var totalMembers = memberIds.Count;
        var totalCohorts = await _dbContext.Cohorts.CountAsync(c => c.InstitutionId == id, cancellationToken);
        var enrollments = await _dbContext.Enrollments
            .AsNoTracking()
            .Where(e => memberIds.Contains(e.StudentId))
            .ToListAsync(cancellationToken);

        var avgProgress = enrollments.Count > 0
            ? Math.Round(enrollments.Average(e => (double)e.ProgressPercent), 1)
            : 0d;

        var completedEnrollments = enrollments.Count(e => e.ProgressPercent >= 100);
        var certificatesIssued = await _dbContext.Certificates
            .CountAsync(c => memberIds.Contains(c.UserId), cancellationToken);

        return Ok(new
        {
            institutionId = id,
            totalMembers,
            totalCohorts,
            totalEnrollments = enrollments.Count,
            completedEnrollments,
            averageProgressPercent = avgProgress,
            certificatesIssued
        });
    }

    private async Task<bool> IsInstitutionAdminAsync(Guid institutionId, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetUserId();
        var isOwner = await _dbContext.Institutions
            .AnyAsync(i => i.Id == institutionId && i.AdminUserId == userId, cancellationToken);
        if (isOwner) return true;

        return await _dbContext.InstitutionMembers
            .AnyAsync(m =>
                m.InstitutionId == institutionId &&
                m.UserId == userId &&
                m.Role == InstitutionRole.InstitutionAdmin,
                cancellationToken);
    }

    private async Task<bool> IsMemberOrAdminAsync(Guid institutionId, CancellationToken cancellationToken)
    {
        if (await IsInstitutionAdminAsync(institutionId, cancellationToken)) return true;
        var userId = _currentUserService.GetUserId();
        return await _dbContext.InstitutionMembers
            .AnyAsync(m => m.InstitutionId == institutionId && m.UserId == userId, cancellationToken);
    }

    public sealed record CreateInstitutionRequest(string Name, string Domain, InstitutionPlan Plan, string? LogoUrl);
    public sealed record AddMemberRequest(Guid UserId, InstitutionRole Role);
    public sealed record BulkAddMembersRequest(IReadOnlyCollection<string> Emails, InstitutionRole Role);
    public sealed record CreateCohortRequest(string Name, string? Description);
}
