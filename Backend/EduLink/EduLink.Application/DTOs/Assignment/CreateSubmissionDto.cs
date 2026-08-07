using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Assignment;

public sealed record CreateSubmissionDto
{
    public Guid AssignmentId { get; init; }
    public Guid StudentId { get; init; }
    public SubmissionType ContentType { get; init; }
    public string Content { get; init; } = string.Empty;
    public string? TextContent { get; init; }
}