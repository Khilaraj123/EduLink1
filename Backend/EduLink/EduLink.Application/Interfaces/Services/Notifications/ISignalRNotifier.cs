using System;
using System.Collections.Generic;
using System.Text;

namespace EduLink.Application.Interfaces.Services.Notifications
{
    public interface ISignalRNotifier
    {
        Task NotifyUserAsync(
            Guid userId,
            string eventName,
            object payload,
            CancellationToken cancellationToken = default);

        Task NotifyUsersAsync(
            IReadOnlyCollection<Guid> userIds,
            string eventName,
            object payload,
            CancellationToken cancellationToken = default);

        Task NotifyGroupAsync(
            string groupName,
            string eventName,
            object payload,
            CancellationToken cancellationToken = default);

        Task BroadcastAsync(
            string eventName,
            object payload,
            CancellationToken cancellationToken = default);
    }
}
