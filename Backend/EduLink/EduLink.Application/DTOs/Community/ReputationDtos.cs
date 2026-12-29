using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Community;

public sealed record ReputationTransactionDto
{
    public Guid Id { get; init; }
    public int Points { get; init; }
    public ReputationReason Reason { get; init; }
    public string SourceType { get; init; } = string.Empty;
    public Guid SourceId { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed record ReputationSummaryDto
{
    public Guid UserId { get; init; }
    public int TotalPoints { get; init; }
    public int Rank { get; init; }
    public IReadOnlyCollection<ReputationTransactionDto> RecentTransactions { get; init; } = [];
}

public sealed record ReputationLeaderboardEntryDto
{
    public int Rank { get; init; }
    public Guid UserId { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string? AvatarUrl { get; init; }
    public int TotalPoints { get; init; }
}
