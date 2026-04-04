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
        var validUntilByEmployee = BuildValidUntilByEmployee(attestations);

        return attestations.Select(a => new AttestationIndexRowDto
        {
            Id = a.Id,
            EmployeeId = a.EmployeeId,
            Date = a.Date,
            Status = a.Status,
            EmployeeFullName = employees.TryGetValue(a.EmployeeId, out var e) ? e : a.EmployeeId.ToString(),
            ResponsibleEngineerFullName = a.ResponsibleEngineerId.HasValue && employees.TryGetValue(a.ResponsibleEngineerId.Value, out var eng)
                ? eng
                : "-",
            ScorePercent = _testResultStore.GetLatestForEmployee(a.EmployeeId)?.ScorePercent,
            CurrentValidUntil = validUntilByEmployee.TryGetValue(a.EmployeeId, out var validUntil)
                ? validUntil
                : null
        })
        .Where(x => string.IsNullOrWhiteSpace(statusFilter) || string.Equals(x.Status.ToString(), statusFilter, StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(x => x.Date)
        .ToList();
    }

    public async Task<IReadOnlyList<AttestationResultRowDto>> GetLatestResultsAsync()
    {
        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var validUntilByEmployee = BuildValidUntilByEmployee(attestations);
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}");

        return BuildResultsWithRetakeReplacement(
            _testResultStore.GetAll(),
            employees,
            validUntilByEmployee);
    }

    private static Dictionary<Guid, DateTime> BuildValidUntilByEmployee(List<AttestationDto> attestations)
    {
        return attestations
            .Where(a => a.Status == Diploma1.Domain.Enums.AttestationStatus.Passed)
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(a => a.Date)
                    .Select(a => a.Date.AddYears(1))
                    .FirstOrDefault());
    }

    private static IReadOnlyList<AttestationResultRowDto> BuildResultsWithRetakeReplacement(
        IReadOnlyList<Diploma1.Application.StoreModels.TestResultItem> allResults,
        Dictionary<Guid, string> employees,
        Dictionary<Guid, DateTime> validUntilByEmployee)
    {
        var rows = new List<AttestationResultRowDto>();

        foreach (var employeeResults in allResults
            .GroupBy(x => x.EmployeeId)
            .Select(g => g.OrderBy(x => x.Date).ToList()))
        {
            var employeeRows = new List<AttestationResultRowDto>();
            int? lastFailedIndex = null;

            foreach (var r in employeeResults)
            {
                var row = new AttestationResultRowDto
                {
                    EmployeeId = r.EmployeeId,
                    EmployeeFullName = employees.TryGetValue(r.EmployeeId, out var fullName) ? fullName : r.UserName,
                    Correct = r.Correct,
                    Total = r.Total,
                    ScorePercent = r.ScorePercent,
                    Passed = r.Passed,
                    Date = r.Date,
                    CurrentValidUntil = validUntilByEmployee.TryGetValue(r.EmployeeId, out var validUntil)
                        ? validUntil
                        : null
                };

                if (!r.Passed)
                {
                    employeeRows.Add(row);
                    lastFailedIndex = employeeRows.Count - 1;
                    continue;
                }

                if (lastFailedIndex.HasValue)
                {
                    employeeRows.RemoveAt(lastFailedIndex.Value);
                    row.IsRetaken = true;
                    lastFailedIndex = null;
                }

                employeeRows.Add(row);
            }

            rows.AddRange(employeeRows);
        }

        return rows
            .OrderByDescending(x => x.Date)
            .ToList();
    }
}
