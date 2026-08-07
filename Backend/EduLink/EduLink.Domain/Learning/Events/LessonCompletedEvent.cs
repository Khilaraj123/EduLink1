using EduLink.Domain.Common;

namespace EduLink.Domain.Learning.Events
{
    public sealed record LessonCompletedEvent(
    Guid LessonId,
    Guid SectionId,
    Guid UserId) : IDomainEvent;
}
