using Microsoft.AspNetCore.SignalR;

namespace SignalRBasics_Server.Hubs
{
    public class ChatHub:Hub
    {
        public async Task SendMessage(string name,string message)
        {
           await Clients.All.SendAsync("recievemessage", name, message);
        }
        
    }
}
