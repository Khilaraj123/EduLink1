using EduLink.Domain.Common;

namespace EduLink.Domain.Community.Aggregates;

public class CommunityMember : AuditableEntity
{
    private CommunityMember() { }

    public CommunityMember(
        Guid communityId,
        Guid userId,
        CommunityRole role = CommunityRole.Member)
    {
        if (communityId == Guid.Empty)
            throw new DomainException("Community ID is required.");
        if (userId == Guid.Empty)
            throw new DomainException("User ID is required.");

        CommunityId = communityId;
        UserId = userId;
        Role = role;
        JoinedAt = DateTime.UtcNow;
    }

    public Guid CommunityId { get; private set; }
    public Guid UserId { get; private set; }
    public CommunityRole Role { get; private set; } = CommunityRole.Member;
    public DateTime JoinedAt { get; private set; }

    public void SetRole(CommunityRole role)
    {
        Role = role;
        MarkUpdated();
    }
}
