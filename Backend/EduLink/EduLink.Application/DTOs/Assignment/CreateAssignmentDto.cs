namespace EduLink.Application.DTOs.Assignment;

public sealed record CreateAssignmentDto
{
    public Guid ClassroomId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime DueDate { get; init; }
    public decimal MaxScore { get; init; }
    public bool AllowLate { get; init; }
}