using EduLink.Application.Interfaces.Services.Notifications;
using EduLink.Infrastructure.Realtime.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace EduLink.Infrastructure.Realtime
{
    public sealed class SignalRNotifier : ISignalRNotifier
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRNotifier(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task BroadcastAsync(
            string eventName,
            object payload,
            CancellationToken cancellationToken = default)
        {
            await _hubContext
                .Clients
                .All
                .SendAsync(eventName, payload, cancellationToken);
        }

        public async Task NotifyGroupAsync(
            string groupName,
            string eventName,
            object payload,
            CancellationToken cancellationToken = default)
        {
            await _hubContext
                .Clients
                .Group(groupName)
                .SendAsync(eventName, payload, cancellationToken);
        }

        public async Task NotifyUserAsync(
            Guid userId,
            string eventName,
            object payload,
            CancellationToken cancellationToken = default)
        {
            await _hubContext
                .Clients
                .User(userId.ToString())
                .SendAsync(eventName, payload, cancellationToken);
        }

        public async Task NotifyUsersAsync(
            IReadOnlyCollection<Guid> userIds,
            string eventName,
            object payload,
            CancellationToken cancellationToken = default)
        {
            var ids = userIds
                .Select(x => x.ToString())
                .ToList();

            await _hubContext
                .Clients
                .Users(ids)
                .SendAsync(eventName, payload, cancellationToken);
        }
    }
}