using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Domain.Notifications.Events;

public sealed record NotificationCreatedEvent(
    Guid NotificationId,
    Guid UserId,
    NotificationType Type,
    string Message) : IDomainEvent;