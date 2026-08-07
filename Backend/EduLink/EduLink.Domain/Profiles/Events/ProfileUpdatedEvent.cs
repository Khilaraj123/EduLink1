using EduLink.Domain.Common;

namespace EduLink.Domain.Profiles.Events;

public sealed record ProfileUpdatedEvent(
    Guid ProfileId,
    Guid UserId
) : IDomainEvent;