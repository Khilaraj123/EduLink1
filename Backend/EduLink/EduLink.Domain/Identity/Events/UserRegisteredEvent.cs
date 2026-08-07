using EduLink.Domain.Common;
using EduLink.Domain.Identity.Aggregates;

namespace EduLink.Domain.Identity.Events
{
    public sealed record UserRegisteredEvent(
    Guid UserId,
    string FullName,
    string Email) : IDomainEvent;
}
