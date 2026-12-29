using EduLink.Application.DTOs.Community;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.Interfaces.Services.Community;

public interface IReputationService
{
    Task AwardAsync(
        Guid userId,
        int points,
        ReputationReason reason,
        string sourceType,
        Guid sourceId,
        bool idempotent = false,
        CancellationToken cancellationToken = default);

    Task<ReputationSummaryDto> GetSummaryAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ReputationLeaderboardEntryDto>> GetLeaderboardAsync(
        int top = 10,
        CancellationToken cancellationToken = default);
}
