namespace EduLink.Application.DTOs.Course;

public sealed record UpdateLessonDto
{
    public string Title { get; init; } = string.Empty;

    public int DurationInSeconds { get; init; }

    public bool IsFree { get; init; }

    public string? Content { get; init; }

    public string? VideoUrl { get; init; }
}