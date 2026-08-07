using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Course;

public sealed record CreateCourseDto
{
    public Guid InstructorId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public string Currency {  get; init; } = string.Empty;
    public string Language { get; init; } = string.Empty;
    public CourseLevel Level { get; init; }
    public bool IsPublished { get; init; }
    public string? ThumbnailUrl { get; init; }
}