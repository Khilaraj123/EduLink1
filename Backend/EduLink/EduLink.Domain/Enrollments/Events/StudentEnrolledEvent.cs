using EduLink.Domain.Common;

namespace EduLink.Domain.Enrollments.Events
{
    public sealed record StudentEnrolledEvent(Guid EnrollmentId, Guid StudentId, Guid CourseId) : IDomainEvent;
}
