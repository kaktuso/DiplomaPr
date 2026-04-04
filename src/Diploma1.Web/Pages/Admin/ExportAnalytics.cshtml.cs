using Diploma1.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Diploma1.Web.Pages.Admin;

[Authorize(Roles = "Administrator,SafetyEngineer")]
public class ExportAnalyticsModel : PageModel
{
    private readonly AnalyticsService _analyticsService;
    private readonly AnalyticsExportService _exportService;

    public ExportAnalyticsModel(AnalyticsService analyticsService, AnalyticsExportService exportService)
    {
        _analyticsService = analyticsService;
        _exportService = exportService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var summary = await _analyticsService.BuildFullSummaryAsync();
        var bytes = _exportService.GenerateAnalyticsReport(summary);

        var fileName = $"Аналитика_ОТ_{DateTime.Now:yyyy-MM-dd_HH-mm}.xlsx";
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }
}
