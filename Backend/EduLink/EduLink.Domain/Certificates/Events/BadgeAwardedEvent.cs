using EduLink.Domain.Common;

namespace EduLink.Domain.Certificates.Events
{
    public sealed record BadgeAwardedEvent(
    Guid BadgeId,
    Guid UserId,
    string BadgeType) : IDomainEvent;
}
