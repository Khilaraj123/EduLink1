namespace EduLink.Application.DTOs.Assignment;

public sealed record UpdateAssignmentDto
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime DueDate { get; init; }
    public decimal MaxScore { get; init; }
    public bool AllowLate { get; init; }
    public bool IsPublished { get; init; }
}