using Diploma1.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Diploma1.Web.Services;

public class DashboardBroadcastService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IHubContext<DashboardHub> _hubContext;

    public DashboardBroadcastService(IServiceProvider serviceProvider, IHubContext<DashboardHub> hubContext)
    {
        _serviceProvider = serviceProvider;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();
            var metrics = scope.ServiceProvider.GetRequiredService<DashboardMetricsService>();
            var summary = await metrics.BuildAsync();

            await _hubContext.Clients.All.SendAsync("dashboardSummaryUpdated", summary, cancellationToken: stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
