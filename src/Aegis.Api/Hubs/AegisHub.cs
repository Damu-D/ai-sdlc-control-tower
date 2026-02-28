using Microsoft.AspNetCore.SignalR;

namespace Aegis.Api.Hubs;

public class AegisHub : Hub
{
    // Frontend clients subscribe to specific PRs or the global dashboard
    public async Task JoinDashboard()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "dashboard");
    }

    public async Task JoinPr(string prId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"pr-{prId}");
    }
}
