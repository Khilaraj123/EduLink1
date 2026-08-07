using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace EduLink.Infrastructure.Realtime.Hubs
{
    [Authorize]
    public class PresenceHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            if (Context.UserIdentifier != null)
            {
                await Clients.Others.SendAsync("UserIsOnline", Context.UserIdentifier);
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (Context.UserIdentifier != null)
            {
                await Clients.Others.SendAsync("UserIsOffline", Context.UserIdentifier);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
