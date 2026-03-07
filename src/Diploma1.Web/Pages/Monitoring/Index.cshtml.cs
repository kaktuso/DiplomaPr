using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

public class MonitoringIndexModel : PageModel
{
    private readonly IMonitoringQueryUseCaseService _queryUseCase;

    public MonitoringIndexModel(IMonitoringQueryUseCaseService queryUseCase)
    {
        _queryUseCase = queryUseCase;
    }

    public List<MonitoringRowDto> Records { get; set; } = new();

    public async Task OnGetAsync()
    {
        Records = (await _queryUseCase.GetRowsAsync()).ToList();
    }
}
