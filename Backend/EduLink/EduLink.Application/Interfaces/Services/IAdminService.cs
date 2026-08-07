using EduLink.Application.DTOs.Admin;

namespace EduLink.Application.Interfaces.Services;

public interface IAdminService
{
    Task<AdminDashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default);

    Task<PagedResultDto<AuditLogDto>> GetAuditLogsAsync(int page = 1, int pageSize = 20, string? action = null, string? entityType = null, CancellationToken cancellationToken = default);
    Task<AuditLogDto?> GetAuditLogByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PagedResultDto<ContentFlagDto>> GetContentFlagsAsync(FlagStatusFilter status = FlagStatusFilter.All, int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<ContentFlagDto> CreateFlagAsync(CreateFlagDto dto, Guid reportedBy, CancellationToken cancellationToken = default);
    Task ResolveFlagAsync(Guid flagId, string resolution, Guid resolvedBy, CancellationToken cancellationToken = default);
    Task DismissFlagAsync(Guid flagId, Guid dismissedBy, CancellationToken cancellationToken = default);

    Task<PagedResultDto<ModerationActionDto>> GetModerationActionsAsync(int page = 1, int pageSize = 20, string? action = null, string? targetType = null, CancellationToken cancellationToken = default);
    Task<ModerationActionDto> PerformModerationAsync(PerformModerationDto dto, Guid moderatorId, CancellationToken cancellationToken = default);
}

public enum FlagStatusFilter
{
    All,
    Pending,
    Reviewed,
    Resolved,
    Dismissed
}
