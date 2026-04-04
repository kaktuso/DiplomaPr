using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using SysDiag = global::System.Diagnostics;

namespace Diploma1.Web.Pages.Admin;

[Authorize(Roles = "Administrator")]
public class SystemHealthModel : PageModel
{
    private readonly HealthCheckService _healthCheckService;
    private readonly IWebHostEnvironment _environment;

    public SystemHealthModel(HealthCheckService healthCheckService, IWebHostEnvironment environment)
    {
        _healthCheckService = healthCheckService;
        _environment = environment;
    }

    public HealthReport? Report { get; set; }
    public SystemInfo Info { get; set; } = new();

    public async Task OnGetAsync()
    {
        Report = await _healthCheckService.CheckHealthAsync();

        Info = new SystemInfo
        {
            EnvironmentName = _environment.EnvironmentName,
            MachineName = Environment.MachineName,
            OsVersion = Environment.OSVersion.ToString(),
            DotNetVersion = Environment.Version.ToString(),
            ProcessorCount = Environment.ProcessorCount,
            WorkingSetMb = Math.Round(Environment.WorkingSet / 1024.0 / 1024.0, 1),
            StartTime = SysDiag.Process.GetCurrentProcess().StartTime,
            Uptime = DateTime.Now - SysDiag.Process.GetCurrentProcess().StartTime,
            ContentRootPath = _environment.ContentRootPath,
            Is64BitProcess = Environment.Is64BitProcess,
            CurrentUtcTime = DateTime.UtcNow,
            ThreadCount = SysDiag.Process.GetCurrentProcess().Threads.Count,
            GcTotalMemoryMb = Math.Round(GC.GetTotalMemory(false) / 1024.0 / 1024.0, 1)
        };
    }

    public static string GetStatusBadge(HealthStatus status) => status switch
    {
        HealthStatus.Healthy => "bg-success",
        HealthStatus.Degraded => "bg-warning text-dark",
        HealthStatus.Unhealthy => "bg-danger",
        _ => "bg-secondary"
    };

    public static string GetStatusText(HealthStatus status) => status switch
    {
        HealthStatus.Healthy => "Работает",
        HealthStatus.Degraded => "Частично",
        HealthStatus.Unhealthy => "Ошибка",
        _ => "Неизвестно"
    };
}

public sealed class SystemInfo
{
    public string EnvironmentName { get; set; } = "";
    public string MachineName { get; set; } = "";
    public string OsVersion { get; set; } = "";
    public string DotNetVersion { get; set; } = "";
    public int ProcessorCount { get; set; }
    public double WorkingSetMb { get; set; }
    public DateTime StartTime { get; set; }
    public TimeSpan Uptime { get; set; }
    public string ContentRootPath { get; set; } = "";
    public bool Is64BitProcess { get; set; }
    public DateTime CurrentUtcTime { get; set; }
    public int ThreadCount { get; set; }
    public double GcTotalMemoryMb { get; set; }
}
