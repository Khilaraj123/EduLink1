using EduLink.Domain.Common;

namespace EduLink.Domain.Assessments.Events
{
    public sealed record AssignmentCreatedEvent(Guid AssignmentId) : IDomainEvent;
}
