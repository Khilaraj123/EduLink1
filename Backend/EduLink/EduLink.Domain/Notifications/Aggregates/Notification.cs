using EduLink.Domain.Common;
using EduLink.Domain.Notifications.Events;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Notifications.Aggregates;

public class Notification : AuditableEntity
{
    private Notification()
    {
        // EF Core
    }

    public Notification(
        Guid userId,
        NotificationType type,
        string message,
        Guid? relatedEntityId = null,
        string? relatedEntityType = null)
    {
        if (userId == Guid.Empty)
            throw new DomainException("User is required.");

        if (string.IsNullOrWhiteSpace(message))
            throw new DomainException("Notification message is required.");

        if (relatedEntityId.HasValue && string.IsNullOrWhiteSpace(relatedEntityType))
            throw new DomainException("Related entity type is required when a related entity is provided.");

        if (!relatedEntityId.HasValue && !string.IsNullOrWhiteSpace(relatedEntityType))
            throw new DomainException("Related entity ID is required when a related entity type is provided.");

        UserId = userId;
        Type = type;
        Message = message;
        RelatedEntityId = relatedEntityId;
        RelatedEntityType = relatedEntityType;
        IsRead = false;

        AddDomainEvent(new NotificationCreatedEvent(Id, UserId, Type, Message));
    }

    public Guid UserId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Message { get; private set; } = default!;
    public bool IsRead { get; private set; }
    public Guid? RelatedEntityId { get; private set; }
    public string? RelatedEntityType { get; private set; }

    public void MarkAsRead()
    {
        if (IsRead)
            throw new DomainException("Notification is already marked as read.");

        IsRead = true;
    }
}