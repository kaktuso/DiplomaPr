using Diploma1.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Diploma1.Web.Pages.Admin;

[Authorize(Roles = "Administrator,SafetyEngineer")]
public class AnalyticsModel : PageModel
{
    private readonly AnalyticsService _analyticsService;

    public AnalyticsModel(AnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    public AnalyticsSummary Summary { get; set; } = new();

    public async Task OnGetAsync()
    {
        Summary = await _analyticsService.BuildFullSummaryAsync();
    }
}
