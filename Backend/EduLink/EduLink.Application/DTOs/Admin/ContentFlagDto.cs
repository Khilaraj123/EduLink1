namespace EduLink.Application.DTOs.Admin;

public sealed record ContentFlagDto
{
    public Guid Id { get; init; }
    public string TargetType { get; init; } = string.Empty;
    public Guid TargetId { get; init; }
    public Guid ReportedBy { get; init; }
    public string? ReportedByName { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string? Resolution { get; init; }
    public Guid? ResolvedBy { get; init; }
    public DateTime CreatedAt { get; init; }
}

public sealed record CreateFlagDto
{
    public string TargetType { get; init; } = string.Empty;
    public Guid TargetId { get; init; }
    public string Reason { get; init; } = string.Empty;
}
