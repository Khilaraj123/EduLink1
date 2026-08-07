using EduLink.Domain.Common;

namespace EduLink.Domain.Profiles.Events;

public sealed record SkillAddedEvent(
    Guid ProfileId,
    Guid UserId,
    string SkillName
) : IDomainEvent;