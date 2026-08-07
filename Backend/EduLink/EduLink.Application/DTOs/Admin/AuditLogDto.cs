namespace EduLink.Application.DTOs.Admin;

public sealed record AuditLogDto
{
    public Guid Id { get; init; }
    public string Action { get; init; } = string.Empty;
    public string EntityType { get; init; } = string.Empty;
    public Guid EntityId { get; init; }
    public Guid? PerformedBy { get; init; }
    public string? PerformedByName { get; init; }
    public string? Details { get; init; }
    public string? IpAddress { get; init; }
    public DateTime CreatedAt { get; init; }
}
