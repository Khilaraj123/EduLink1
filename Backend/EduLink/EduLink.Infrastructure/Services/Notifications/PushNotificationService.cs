using EduLink.Application.Interfaces.Services.Notifications;

namespace EduLink.Infrastructure.Services.Notifications
{
    public class PushNotificationService : IPushNotificationService
    {
        public Task SendAsync(Guid userId, string title, string message, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task SendToManyAsync(IReadOnlyCollection<Guid> userIds, string title, string message, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task SubscribeDeviceAsync(Guid userId, string deviceToken, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task UnsubscribeDeviceAsync(string deviceToken, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
