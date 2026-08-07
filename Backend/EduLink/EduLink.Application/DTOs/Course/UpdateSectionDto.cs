namespace EduLink.Application.DTOs.Course;

public sealed record UpdateSectionDto
{
    public string Title { get; init; } = string.Empty;
    public int OrderIndex { get; init; }
}