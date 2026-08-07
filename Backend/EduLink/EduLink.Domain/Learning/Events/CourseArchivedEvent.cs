using EduLink.Domain.Common;

namespace EduLink.Domain.Learning.Events
{
    public sealed record CourseArchivedEvent(
    Guid CourseId,
    Guid InstructorId,
    string Title) : IDomainEvent;
}
