using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Web.Services;

public class MonitoringIndexModel : PagedPageModel
{
    private readonly IMonitoringQueryUseCaseService _queryUseCase;
    private readonly IAttestationService _attestationService;
    private readonly IAttestationQueryUseCaseService _attestationQueryUseCase;
    private readonly IAccidentCounterService _accidentCounterService;
    private readonly IPpeInventoryStoreService _ppeInventoryStore;
    private readonly IBriefingStoreService _briefingStore;
    private readonly IMedicalCommissionStoreService _medicalCommissionStore;

    public MonitoringIndexModel(
        IMonitoringQueryUseCaseService queryUseCase,
        IAttestationService attestationService,
        IAttestationQueryUseCaseService attestationQueryUseCase,
        IAccidentCounterService accidentCounterService,
        IPpeInventoryStoreService ppeInventoryStore,
        IBriefingStoreService briefingStore,
        IMedicalCommissionStoreService medicalCommissionStore)
    {
        _queryUseCase = queryUseCase;
        _attestationService = attestationService;
        _attestationQueryUseCase = attestationQueryUseCase;
        _accidentCounterService = accidentCounterService;
        _ppeInventoryStore = ppeInventoryStore;
        _briefingStore = briefingStore;
        _medicalCommissionStore = medicalCommissionStore;
    }

    public List<MonitoringRowDto> Records { get; set; } = new();
    public List<ChartPoint> AttestationStatusChart { get; set; } = new();
    public List<ChartPoint> MonthlyAttestationChart { get; set; } = new();
    public List<ChartPoint> MonthlyScoreChart { get; set; } = new();
    public List<ChartPoint> AccidentDependencyChart { get; set; } = new();
    public List<ChartPoint> PpeByTypeChart { get; set; } = new();
    public List<ChartPoint> PpeResultChart { get; set; } = new();
    public List<ChartPoint> BriefingByTypeChart { get; set; } = new();
    public List<ChartPoint> BriefingResultChart { get; set; } = new();
    public List<ChartPoint> MedicalByTypeChart { get; set; } = new();
    public List<ChartPoint> MedicalResultChart { get; set; } = new();
    public int AccidentCount { get; set; }
    public double AverageScorePercent { get; set; }
    public int MaxAttestationStatusValue { get; set; } = 1;
    public int MaxMonthlyAttestationValue { get; set; } = 1;
    public int MaxAccidentDependencyValue { get; set; } = 1;
    public int MaxPpeByTypeValue { get; set; } = 1;
    public int MaxPpeResultValue { get; set; } = 1;
    public int MaxBriefingByTypeValue { get; set; } = 1;
    public int MaxBriefingResultValue { get; set; } = 1;
    public int MaxMedicalByTypeValue { get; set; } = 1;
    public int MaxMedicalResultValue { get; set; } = 1;
    public string RecordsPagerBaseUrl { get; set; } = string.Empty;
    public bool CanManageStatistics => User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer");

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool? OnlyViolations { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Tab { get; set; }

    private const int PageSize = 10;

    public class ChartPoint
    {
        public string Label { get; set; } = string.Empty;
        public double Value { get; set; }
    }

    public async Task OnGetAsync()
    {
        Tab = string.IsNullOrWhiteSpace(Tab) ? "records" : Tab;

        var all = (await _queryUseCase.GetRowsAsync())
            .Where(r => (string.IsNullOrWhiteSpace(Search)
                        || r.FullName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || r.Position.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || r.Department.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || r.Workplace.Contains(Search, StringComparison.OrdinalIgnoreCase))
                       && (!OnlyViolations.HasValue || r.IsViolation == OnlyViolations.Value))
            .ToList();

        Records = ApplyPaging(all, PageSize);
        RecordsPagerBaseUrl = $"?Search={Uri.EscapeDataString(Search ?? string.Empty)}&OnlyViolations={(OnlyViolations.HasValue ? OnlyViolations.Value.ToString().ToLowerInvariant() : string.Empty)}&Tab=records";

        if (CanManageStatistics)
            await LoadStatisticsAsync();
    }

    public IActionResult OnPostIncrementAccidents()
    {
        if (!CanManageStatistics)
            return Forbid();

        _accidentCounterService.Increment();
        return RedirectToPage(new { Search, OnlyViolations, Tab = "stats" });
    }

    public IActionResult OnPostResetAccidents()
    {
        if (!CanManageStatistics)
            return Forbid();

        _accidentCounterService.Reset();
        return RedirectToPage(new { Search, OnlyViolations, Tab = "stats" });
    }

    private async Task LoadStatisticsAsync()
    {
        AccidentCount = _accidentCounterService.GetCount();

        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var results = (await _attestationQueryUseCase.GetLatestResultsAsync()).ToList();

        AttestationStatusChart = new List<ChartPoint>
        {
            new() { Label = "В процессе", Value = attestations.Count(a => a.Status == AttestationStatus.InProgress) },
            new() { Label = "Пройдена", Value = attestations.Count(a => a.Status == AttestationStatus.Passed) },
            new() { Label = "Не пройдена", Value = attestations.Count(a => a.Status == AttestationStatus.Failed) },
            new() { Label = "Просрочена", Value = attestations.Count(a => a.Status == AttestationStatus.Expired) }
        };
        MaxAttestationStatusValue = Math.Max(1, AttestationStatusChart.Any() ? (int)AttestationStatusChart.Max(x => x.Value) : 1);

        var monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
        MonthlyAttestationChart = Enumerable.Range(0, 6)
            .Select(offset => monthStart.AddMonths(offset))
            .Select(month => new ChartPoint
            {
                Label = month.ToString("MM.yyyy"),
                Value = attestations.Count(a => a.Date.Year == month.Year && a.Date.Month == month.Month)
            })
            .ToList();
        MaxMonthlyAttestationValue = Math.Max(1, MonthlyAttestationChart.Any() ? (int)MonthlyAttestationChart.Max(x => x.Value) : 1);

        MonthlyScoreChart = Enumerable.Range(0, 6)
            .Select(offset => monthStart.AddMonths(offset))
            .Select(month =>
            {
                var monthResults = results
                    .Where(r => r.Date.Year == month.Year && r.Date.Month == month.Month)
                    .ToList();

                return new ChartPoint
                {
                    Label = month.ToString("MM.yyyy"),
                    Value = monthResults.Any() ? monthResults.Average(x => x.ScorePercent) : 0
                };
            })
            .ToList();

        AverageScorePercent = results.Any() ? results.Average(x => x.ScorePercent) : 0;
        var failedResults = results.Count(r => !r.Passed);
        var passedResults = results.Count(r => r.Passed);

        AccidentDependencyChart = new List<ChartPoint>
        {
            new() { Label = "Несчастные случаи", Value = AccidentCount },
            new() { Label = "Несданные аттестации", Value = failedResults },
            new() { Label = "Сданные аттестации", Value = passedResults }
        };
        MaxAccidentDependencyValue = Math.Max(1, AccidentDependencyChart.Any() ? (int)AccidentDependencyChart.Max(x => x.Value) : 1);

        var ppe = _ppeInventoryStore.GetAll().ToList();
        PpeByTypeChart = ppe
            .GroupBy(x => x.InventoryType)
            .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
            .OrderByDescending(x => x.Value)
            .ToList();
        PpeResultChart = new List<ChartPoint>
        {
            new() { Label = "Запланировано", Value = ppe.Count(x => !x.IsCompleted) },
            new() { Label = "Завершено", Value = ppe.Count(x => x.IsCompleted) }
        };
        MaxPpeByTypeValue = Math.Max(1, PpeByTypeChart.Any() ? (int)PpeByTypeChart.Max(x => x.Value) : 1);
        MaxPpeResultValue = Math.Max(1, PpeResultChart.Any() ? (int)PpeResultChart.Max(x => x.Value) : 1);

        var briefings = _briefingStore.GetAll().ToList();
        BriefingByTypeChart = briefings
            .GroupBy(x => x.BriefingType)
            .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
            .OrderByDescending(x => x.Value)
            .ToList();
        BriefingResultChart = new List<ChartPoint>
        {
            new() { Label = "Запланировано", Value = briefings.Count(x => !x.IsCompleted) },
            new() { Label = "Проведено", Value = briefings.Count(x => x.IsCompleted) }
        };
        MaxBriefingByTypeValue = Math.Max(1, BriefingByTypeChart.Any() ? (int)BriefingByTypeChart.Max(x => x.Value) : 1);
        MaxBriefingResultValue = Math.Max(1, BriefingResultChart.Any() ? (int)BriefingResultChart.Max(x => x.Value) : 1);

        var medical = _medicalCommissionStore.GetAll().ToList();
        MedicalByTypeChart = medical
            .GroupBy(x => x.CommissionType)
            .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
            .OrderByDescending(x => x.Value)
            .ToList();
        MedicalResultChart = medical
            .GroupBy(x => x.Result)
            .Select(g => new ChartPoint { Label = g.Key, Value = g.Count() })
            .OrderByDescending(x => x.Value)
            .ToList();
        MaxMedicalByTypeValue = Math.Max(1, MedicalByTypeChart.Any() ? (int)MedicalByTypeChart.Max(x => x.Value) : 1);
        MaxMedicalResultValue = Math.Max(1, MedicalResultChart.Any() ? (int)MedicalResultChart.Max(x => x.Value) : 1);
    }
}
