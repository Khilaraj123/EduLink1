using EduLink.Domain.Common;

namespace EduLink.Domain.Identity.Aggregates;

public class Follow : BaseEntity
{
    private Follow()
    {
    }

    public Follow(Guid followerId, Guid followingId)
    {
        if (followerId == Guid.Empty)
            throw new DomainException("Follower ID is required.");

        if (followingId == Guid.Empty)
            throw new DomainException("Following ID is required.");

        if (followerId == followingId)
            throw new DomainException("You cannot follow yourself.");

        FollowerId = followerId;
        FollowingId = followingId;
        FollowedAt = DateTime.UtcNow;
    }

    public Guid FollowerId { get; private set; }
    public Guid FollowingId { get; private set; }
    public DateTime FollowedAt { get; private set; }

    // Navigation properties (optional for EF Core)
     public virtual User? Follower { get; private set; }
     public virtual User? Following { get; private set; }
}