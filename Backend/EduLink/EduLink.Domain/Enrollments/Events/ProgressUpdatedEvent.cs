using EduLink.Domain.Common;

namespace EduLink.Domain.Enrollments.Events
{
    public sealed record ProgressUpdatedEvent(
    Guid EnrollmentId,
    Guid StudentId,
    Guid CourseId,
    decimal NewProgress) : IDomainEvent;
}
