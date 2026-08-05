using Microsoft.AspNetCore.SignalR;

namespace Restaurant.API.Hubs
{
    public class OrderHub : Hub
    {

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

    }
}