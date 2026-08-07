namespace EduLink.Application.DTOs.Course;

public sealed record CreateReviewDto
{
    public Guid CourseId { get; init; }
    public Guid UserId { get; init; }
    public int Rating { get; init; }
    public string Comment { get; init; } = string.Empty;
}