namespace AppointmentBookingSystemWeb.Hub;

using Microsoft.AspNetCore.SignalR;

public class NotificationHub : Hub
{
    public async Task SendMessage(string message)
    {
        await Clients.All.SendAsync("notify", message);
    }
    public string GetConnectionId()
    {
        return Context.ConnectionId;
    }
}
