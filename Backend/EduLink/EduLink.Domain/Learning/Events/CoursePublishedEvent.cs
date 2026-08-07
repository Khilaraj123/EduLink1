using EduLink.Domain.Common;
using EduLink.Domain.Learning.Aggregates;

namespace EduLink.Domain.Learning.Events
{
    public sealed record CoursePublishedEvent(
    Guid CourseId,
    Guid InstructorId,
    string Title) : IDomainEvent;
}
