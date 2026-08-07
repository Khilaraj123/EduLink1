using EduLink.Application.DTOs.Common;

namespace EduLink.Application.DTOs.Assignment;

public sealed record AssignmentDto
{
    public Guid Id { get; init; }
    public Guid ClassroomId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime DueDate { get; init; }
    public decimal MaxScore { get; init; }
    public bool AllowLate { get; init; }
    public bool IsPublished { get; init; }
    public DateTime CreatedAt { get; init; }
    public IReadOnlyCollection<RubricDto> Rubrics { get; init; } = [];
    public IReadOnlyCollection<FileUploadDto> Attachments { get; init; } = [];
}