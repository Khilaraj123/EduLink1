using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EduLink.Infrastructure.Realtime.Hubs
{
    [Authorize]
    public class LiveSessionHub : Hub
    {
        public async Task SendMessage(string message)
        {
            var user = Context.UserIdentifier ?? Context.User?.Identity?.Name ?? "Unknown";
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
