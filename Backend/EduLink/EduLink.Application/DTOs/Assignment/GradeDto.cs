namespace EduLink.Application.DTOs.Assignment;

public sealed record GradeDto
{
    public Guid SubmissionId { get; init; }
    public decimal Score { get; init; }
    public decimal MaxScore { get; init; }
    public string Feedback { get; init; } = string.Empty;
    public Guid GradedByUserId { get; init; }
    public DateTime? GradedAt { get; init; }
}