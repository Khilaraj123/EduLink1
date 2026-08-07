namespace EduLink.Application.Interfaces.Services.Notifications
{
    public interface INotificationService
    {
        Task SendInAppNotificationAsync(
            Guid userId,
            string title,
            string message,
            CancellationToken cancellationToken = default);

        Task SendEmailNotificationAsync(
            string email,
            string subject,
            string message,
            CancellationToken cancellationToken = default);

        Task SendPushNotificationAsync(
            Guid userId,
            string title,
            string message,
            CancellationToken cancellationToken = default);
    }
}
