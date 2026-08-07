using EduLink.Domain.SharedKernel.Enums;

namespace EduLink.Application.DTOs.Notification
{
    public sealed record NotificationDto
    {
        public Guid Id { get; init; }
        public Guid UserId { get; init; }
        public NotificationType Type { get; init; }
        public string Message { get; init; } = string.Empty;
        public bool IsRead { get; init; }
        public Guid? RelatedEntityId { get; init; }
        public string? RelatedEntityType { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
