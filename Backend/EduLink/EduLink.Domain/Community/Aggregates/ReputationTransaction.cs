using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Community.Aggregates;

public class ReputationTransaction : BaseEntity
{
    private ReputationTransaction() { }

    public ReputationTransaction(
        Guid userId,
        int points,
        ReputationReason reason,
        string sourceType,
        Guid sourceId)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        if (points == 0)
            throw new DomainException("Reputation points delta cannot be zero.");

        if (string.IsNullOrWhiteSpace(sourceType))
            throw new DomainException("Source type is required.");

        if (sourceId == Guid.Empty)
            throw new DomainException("Source ID is required.");

        UserId = userId;
        Points = points;
        Reason = reason;
        SourceType = sourceType;
        SourceId = sourceId;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid UserId { get; private set; }
    public int Points { get; private set; }
    public ReputationReason Reason { get; private set; }
    public string SourceType { get; private set; } = default!;
    public Guid SourceId { get; private set; }
    public DateTime CreatedAt { get; private set; }
}
