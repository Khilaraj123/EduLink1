using Microsoft.AspNetCore.SignalR;

namespace EduLink.Infrastructure.Realtime.Hubs
{
    public class LiveSessionHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
