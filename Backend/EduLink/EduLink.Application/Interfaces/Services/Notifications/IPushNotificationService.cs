namespace EduLink.Application.Interfaces.Services.Notifications
{
    public interface IPushNotificationService
    {
        Task SendAsync(
            Guid userId,
            string title,
            string message,
            CancellationToken cancellationToken = default);

        Task SendToManyAsync(
            IReadOnlyCollection<Guid> userIds,
            string title,
            string message,
            CancellationToken cancellationToken = default);

        Task SubscribeDeviceAsync(
            Guid userId,
            string deviceToken,
            CancellationToken cancellationToken = default);

        Task UnsubscribeDeviceAsync(
            string deviceToken,
            CancellationToken cancellationToken = default);
    }
}
