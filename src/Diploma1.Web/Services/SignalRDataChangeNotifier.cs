using Diploma1.Application.Interfaces;
using Diploma1.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Diploma1.Web.Services;

public class SignalRDataChangeNotifier : IDataChangeNotifier
{
    private readonly IHubContext<DashboardHub> _hubContext;

    public SignalRDataChangeNotifier(IHubContext<DashboardHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyDataChangedAsync(CancellationToken cancellationToken = default)
    {
        return _hubContext.Clients.All.SendAsync("dataChanged", cancellationToken);
    }
}
