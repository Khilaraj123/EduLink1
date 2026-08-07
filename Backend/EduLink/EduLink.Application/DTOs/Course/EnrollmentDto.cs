namespace EduLink.Application.DTOs.Course;

public sealed record EnrollmentDto
{
    public Guid Id { get; init; }
    public Guid StudentId { get; init; }
    public Guid CourseId { get; init; }
    public DateTime EnrolledAt { get; init; }
    public DateTime? CompletedAt { get; init; }
    public decimal ProgressPercentage { get; init; }
}