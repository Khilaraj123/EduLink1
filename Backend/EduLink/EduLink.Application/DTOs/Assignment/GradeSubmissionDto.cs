namespace EduLink.Application.DTOs.Assignment;

public sealed record GradeSubmissionDto
{
    public Guid SubmissionId { get; init; }
    public decimal Score { get; init; }
    public string Feedback { get; init; } = string.Empty;
}