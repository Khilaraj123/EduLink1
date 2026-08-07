namespace EduLink.Domain.Assessments.Events
{
    public sealed record SubmissionGradedEvent(
    Guid SubmissionId,
    decimal Score);
}
