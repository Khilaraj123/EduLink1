namespace EduLink.Application.DTOs.Course;

public sealed record UpdateReviewDto
{
    public int Rating { get; init; }
    public string Comment { get; init; } = string.Empty;
}