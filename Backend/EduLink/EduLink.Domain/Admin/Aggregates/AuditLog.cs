using EduLink.Domain.Common;

namespace EduLink.Domain.Admin.Aggregates;

public class AuditLog : AuditableEntity
{
    private AuditLog() { }

    public AuditLog(string action, string entityType, Guid entityId, Guid? performedBy, string? details, string? ipAddress)
    {
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        PerformedBy = performedBy;
        Details = details;
        IpAddress = ipAddress;
    }

    public string Action { get; private set; } = default!;
    public string EntityType { get; private set; } = default!;
    public Guid EntityId { get; private set; }
    public Guid? PerformedBy { get; private set; }
    public string? Details { get; private set; }
    public string? IpAddress { get; private set; }
}
