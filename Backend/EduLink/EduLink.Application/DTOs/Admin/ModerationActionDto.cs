namespace EduLink.Application.DTOs.Admin;

public sealed record ModerationActionDto
{
    public Guid Id { get; init; }
    public string Action { get; init; } = string.Empty;
    public string TargetType { get; init; } = string.Empty;
    public Guid TargetId { get; init; }
    public Guid ModeratorId { get; init; }
    public string? ModeratorName { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? Notes { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed record PerformModerationDto
{
    public string Action { get; init; } = string.Empty;
    public string TargetType { get; init; } = string.Empty;
    public Guid TargetId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? Notes { get; init; }
}
