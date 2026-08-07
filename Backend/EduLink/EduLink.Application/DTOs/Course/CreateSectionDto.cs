namespace EduLink.Application.DTOs.Course;

public sealed record CreateSectionDto
{
    public string Title { get; init; } = string.Empty;
    public int OrderIndex { get; init; }
}