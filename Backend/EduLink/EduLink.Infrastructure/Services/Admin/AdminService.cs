using EduLink.Application.DTOs.Admin;
using EduLink.Application.Interfaces.Persistence;
using EduLink.Application.Interfaces.Services;
using EduLink.Domain.Admin.Aggregates;
using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EduLink.Infrastructure.Services.Admin;

public sealed class AdminService : IAdminService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ILogger<AdminService> _logger;

    public AdminService(IApplicationDbContext dbContext, ILogger<AdminService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var users = await _dbContext.Users.ToListAsync(cancellationToken);
        var courses = await _dbContext.Courses.ToListAsync(cancellationToken);
        var enrollments = await _dbContext.Enrollments.ToListAsync(cancellationToken);
        var payments = await _dbContext.Payments.ToListAsync(cancellationToken);

        var totalRevenue = payments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Amount.Amount);

        return new AdminDashboardDto
        {
            Users = new UserSummaryDto
            {
                Total = users.Count,
                Active = users.Count(u => u.IsActive),
                Inactive = users.Count(u => !u.IsActive),
                Verified = users.Count(u => u.IsVerified),
                Students = 0,
                Instructors = 0,
                Admins = 0
            },
            Courses = new CourseSummaryDto
            {
                Total = courses.Count,
                Published = courses.Count(c => c.Status == CourseStatus.Published),
                Draft = courses.Count(c => c.Status == CourseStatus.Draft),
                Archived = courses.Count(c => c.Status == CourseStatus.Archived)
            },
            Enrollments = new EnrollmentSummaryDto
            {
                Total = enrollments.Count,
                Completed = enrollments.Count(e => e.IsCompleted),
                InProgress = enrollments.Count(e => !e.IsCompleted),
                AverageProgress = enrollments.Any() ? (double)enrollments.Average(e => e.ProgressPercent) : 0
            },
            Revenue = new RevenueSummaryDto
            {
                TotalRevenue = totalRevenue,
                MonthlyRevenue = payments
                    .Where(p => p.Status == PaymentStatus.Completed && p.CreatedAt >= DateTime.UtcNow.AddMonths(-1))
                    .Sum(p => p.Amount.Amount),
                TotalTransactions = payments.Count,
                Currency = "USD"
            }
        };
    }

    public async Task<PagedResultDto<AuditLogDto>> GetAuditLogsAsync(int page = 1, int pageSize = 20, string? action = null, string? entityType = null, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = _dbContext.AuditLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(l => l.Action == action);
        if (!string.IsNullOrWhiteSpace(entityType))
            query = query.Where(l => l.EntityType == entityType);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new AuditLogDto
            {
                Id = l.Id,
                Action = l.Action,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                PerformedBy = l.PerformedBy,
                Details = l.Details,
                IpAddress = l.IpAddress,
                CreatedAt = l.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<AuditLogDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<AuditLogDto?> GetAuditLogByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AuditLogs
            .Where(l => l.Id == id)
            .Select(l => new AuditLogDto
            {
                Id = l.Id,
                Action = l.Action,
                EntityType = l.EntityType,
                EntityId = l.EntityId,
                PerformedBy = l.PerformedBy,
                Details = l.Details,
                IpAddress = l.IpAddress,
                CreatedAt = l.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PagedResultDto<ContentFlagDto>> GetContentFlagsAsync(FlagStatusFilter status = FlagStatusFilter.All, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = _dbContext.ContentFlags.AsQueryable();

        if (status != FlagStatusFilter.All)
        {
            var flagStatus = Enum.Parse<FlagStatus>(status.ToString());
            query = query.Where(f => f.Status == flagStatus);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(f => f.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(f => new ContentFlagDto
            {
                Id = f.Id,
                TargetType = f.TargetType,
                TargetId = f.TargetId,
                ReportedBy = f.ReportedBy,
                Reason = f.Reason,
                Status = f.Status.ToString(),
                Resolution = f.Resolution,
                ResolvedBy = f.ResolvedBy,
                CreatedAt = f.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ContentFlagDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ContentFlagDto> CreateFlagAsync(CreateFlagDto dto, Guid reportedBy, CancellationToken cancellationToken = default)
    {
        var flag = new ContentFlag(dto.TargetType, dto.TargetId, reportedBy, dto.Reason);
        _dbContext.ContentFlags.Add(flag);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Content flag {FlagId} created by {User} on {TargetType}:{TargetId}", flag.Id, reportedBy, dto.TargetType, dto.TargetId);

        return new ContentFlagDto
        {
            Id = flag.Id,
            TargetType = flag.TargetType,
            TargetId = flag.TargetId,
            ReportedBy = flag.ReportedBy,
            Reason = flag.Reason,
            Status = flag.Status.ToString(),
            CreatedAt = flag.CreatedAt
        };
    }

    public async Task ResolveFlagAsync(Guid flagId, string resolution, Guid resolvedBy, CancellationToken cancellationToken = default)
    {
        var flag = await _dbContext.ContentFlags.FirstOrDefaultAsync(f => f.Id == flagId, cancellationToken);
        if (flag is null)
            throw new Domain.Common.DomainException("Content flag not found.");

        flag.Resolve(resolution, resolvedBy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Content flag {FlagId} resolved by {User}", flagId, resolvedBy);
    }

    public async Task DismissFlagAsync(Guid flagId, Guid dismissedBy, CancellationToken cancellationToken = default)
    {
        var flag = await _dbContext.ContentFlags.FirstOrDefaultAsync(f => f.Id == flagId, cancellationToken);
        if (flag is null)
            throw new Domain.Common.DomainException("Content flag not found.");

        flag.Dismiss(dismissedBy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Content flag {FlagId} dismissed by {User}", flagId, dismissedBy);
    }

    public async Task<PagedResultDto<ModerationActionDto>> GetModerationActionsAsync(int page = 1, int pageSize = 20, string? action = null, string? targetType = null, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var query = _dbContext.ModerationActions.AsQueryable();

        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(m => m.Action == action);
        if (!string.IsNullOrWhiteSpace(targetType))
            query = query.Where(m => m.TargetType == targetType);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new ModerationActionDto
            {
                Id = m.Id,
                Action = m.Action,
                TargetType = m.TargetType,
                TargetId = m.TargetId,
                ModeratorId = m.ModeratorId,
                Reason = m.Reason,
                Notes = m.Notes,
                CreatedAt = m.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ModerationActionDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ModerationActionDto> PerformModerationAsync(PerformModerationDto dto, Guid moderatorId, CancellationToken cancellationToken = default)
    {
        var action = new ModerationAction(dto.Action, dto.TargetType, dto.TargetId, moderatorId, dto.Reason, dto.Notes);
        _dbContext.ModerationActions.Add(action);
        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Moderation action {ActionId} performed by {Moderator}: {Action} on {TargetType}:{TargetId}",
            action.Id, moderatorId, dto.Action, dto.TargetType, dto.TargetId);

        return new ModerationActionDto
        {
            Id = action.Id,
            Action = action.Action,
            TargetType = action.TargetType,
            TargetId = action.TargetId,
            ModeratorId = action.ModeratorId,
            Reason = action.Reason,
            Notes = action.Notes,
            CreatedAt = action.CreatedAt
        };
    }
}
