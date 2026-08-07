namespace EduLink.Application.DTOs.Classroom;

public sealed record CreateClassroomDto
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public Guid InstructorId { get; init; }
    public Guid? CourseId { get; init; }
}