namespace EduLink.Application.DTOs.Course;

public sealed record CreateEnrollmentDto
{
    public Guid StudentId { get; init; }
    public Guid CourseId { get; init; }
    public Guid PaymentId { get; init; }
}