using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Web.Services;

public class AttestationsIndexModel : PageModel
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly TestResultStoreService _testResultStore;

    public AttestationsIndexModel(IAttestationService attestationService, IEmployeeService employeeService, TestResultStoreService testResultStore)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _testResultStore = testResultStore;
    }

    public List<AttestationRow> Attestations { get; set; } = new();
    public List<ResultRow> LatestResults { get; set; } = new();
    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    public class AttestationRow
    {
        public Guid Id { get; set; }
        public string EmployeeFullName { get; set; } = string.Empty;
        public string ResponsibleEngineerFullName { get; set; } = "-";
        public DateTime Date { get; set; }
        public AttestationStatus Status { get; set; }
        public int? ScorePercent { get; set; }
    }

    public class ResultRow
    {
        public string EmployeeFullName { get; set; } = string.Empty;
        public int Correct { get; set; }
        public int Total { get; set; }
        public int ScorePercent { get; set; }
        public bool Passed { get; set; }
        public DateTime Date { get; set; }
    }

    public async Task OnGetAsync()
    {
        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}");

        Attestations = attestations.Select(a => new AttestationRow
        {
            Id = a.Id,
            Date = a.Date,
            Status = a.Status,
            EmployeeFullName = employees.TryGetValue(a.EmployeeId, out var e) ? e : a.EmployeeId.ToString(),
            ResponsibleEngineerFullName = a.ResponsibleEngineerId.HasValue && employees.TryGetValue(a.ResponsibleEngineerId.Value, out var eng)
                ? eng
                : "-",
            ScorePercent = _testResultStore.GetLatestForEmployee(a.EmployeeId)?.ScorePercent
        })
        .Where(x => string.IsNullOrWhiteSpace(StatusFilter) || string.Equals(x.Status.ToString(), StatusFilter, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(x => x.Date)
        .ToList();

        LatestResults = _testResultStore.GetAll()
            .GroupBy(r => r.EmployeeId)
            .Select(g => g.OrderByDescending(x => x.Date).First())
            .Select(r => new ResultRow
            {
                EmployeeFullName = employees.TryGetValue(r.EmployeeId, out var fullName) ? fullName : r.UserName,
                Correct = r.Correct,
                Total = r.Total,
                ScorePercent = r.ScorePercent,
                Passed = r.Passed,
                Date = r.Date
            })
            .OrderByDescending(x => x.Date)
            .ToList();
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id)
    {
        var attestation = await _attestationService.GetByIdAsync(id);
        if (attestation != null)
        {
            attestation.Status = AttestationStatus.Passed;
            await _attestationService.UpdateAsync(attestation);
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCancelAsync(Guid id)
    {
        var attestation = await _attestationService.GetByIdAsync(id);
        if (attestation is not null)
        {
            await _attestationService.DeleteAsync(id);
        }

        return RedirectToPage();
    }
}
