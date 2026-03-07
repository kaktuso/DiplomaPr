using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

namespace Diploma1.Application.UseCases;

public class AttestationQueryUseCaseService : IAttestationQueryUseCaseService
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly ITestResultStoreService _testResultStore;

    public AttestationQueryUseCaseService(
        IAttestationService attestationService,
        IEmployeeService employeeService,
        ITestResultStoreService testResultStore)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _testResultStore = testResultStore;
    }

    public async Task<IReadOnlyList<AttestationIndexRowDto>> GetAttestationsAsync(string? statusFilter)
    {
        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}");

        return attestations.Select(a => new AttestationIndexRowDto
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
        .Where(x => string.IsNullOrWhiteSpace(statusFilter) || string.Equals(x.Status.ToString(), statusFilter, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(x => x.Date)
        .ToList();
    }

    public async Task<IReadOnlyList<AttestationResultRowDto>> GetLatestResultsAsync()
    {
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}");

        return _testResultStore.GetAll()
            .GroupBy(r => r.EmployeeId)
            .Select(g => g.OrderByDescending(x => x.Date).First())
            .Select(r => new AttestationResultRowDto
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
}
