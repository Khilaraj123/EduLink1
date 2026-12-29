using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Community.Aggregates;

public class Vote : BaseEntity
{
    private Vote() { }

    public Vote(Guid userId, VoteTargetType targetType, Guid targetId, int value)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        if (targetId == Guid.Empty)
            throw new DomainException("Target ID is required.");

        if (value is not (1 or -1))
            throw new DomainException("Vote value must be 1 (upvote) or -1 (downvote).");

        UserId = userId;
        TargetType = targetType;
        TargetId = targetId;
        Value = value;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid UserId { get; private set; }
    public VoteTargetType TargetType { get; private set; }
    public Guid TargetId { get; private set; }
    public int Value { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public void UpdateValue(int value)
    {
        if (value is not (1 or -1))
            throw new DomainException("Vote value must be 1 (upvote) or -1 (downvote).");

        if (Value == value)
            throw new DomainException("Vote already has this value.");

        Value = value;
        UpdatedAt = DateTime.UtcNow;
    }
}
