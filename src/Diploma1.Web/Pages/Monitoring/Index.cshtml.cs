using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

public class MonitoringIndexModel : PagedPageModel
{
    private readonly IMonitoringQueryUseCaseService _queryUseCase;

    public MonitoringIndexModel(IMonitoringQueryUseCaseService queryUseCase)
    {
        _queryUseCase = queryUseCase;
    }

    public List<MonitoringRowDto> Records { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? OnlyViolations { get; set; }

    private const int PageSize = 10;

    public async Task OnGetAsync()
    {
        var all = (await _queryUseCase.GetRowsAsync())
            .Where(r => (string.IsNullOrWhiteSpace(Search)
                        || r.FullName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || r.Position.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || r.Department.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || r.Workplace.Contains(Search, StringComparison.OrdinalIgnoreCase))
                       && (!OnlyViolations.HasValue || r.IsViolation == OnlyViolations.Value))
            .ToList();

        Records = ApplyPaging(all, PageSize);
    }
}
