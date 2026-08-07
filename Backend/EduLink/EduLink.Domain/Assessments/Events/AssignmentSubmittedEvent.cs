using EduLink.Domain.Assessments.Aggregates;
using EduLink.Domain.Common;

namespace EduLink.Domain.Assessments.Events
{
    public sealed record AssignmentSubmittedEvent(Submission Submission) : IDomainEvent;
}
