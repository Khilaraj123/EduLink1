using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Course;

public sealed record UpdateCourseDto
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Currency { get; init;  } = string.Empty;
    public CourseLevel Level { get; init; }
    public string Language { get; init; } = string.Empty;
    public string? ThumbnailUrl { get; init; }
}