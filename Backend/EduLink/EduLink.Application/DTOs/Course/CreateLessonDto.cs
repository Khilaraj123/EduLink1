using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Course;

public sealed record CreateLessonDto
{
    public string Title { get; init; } = string.Empty;

    public LessonType Type { get; init; }

    public int OrderIndex { get; init; }

    public int DurationInSeconds { get; init; }

    public bool IsFree { get; init; }

    public string? Content { get; init; }

    public string? VideoUrl { get; init; }
}