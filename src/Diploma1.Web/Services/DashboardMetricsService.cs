using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Web.Models;

namespace Diploma1.Web.Services;

public class DashboardMetricsService
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IWorkplaceService _workplaceService;
    private readonly IAttestationService _attestationService;
    private readonly IMonitoringService _monitoringService;

    public DashboardMetricsService(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        IWorkplaceService workplaceService,
        IAttestationService attestationService,
        IMonitoringService monitoringService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _workplaceService = workplaceService;
        _attestationService = attestationService;
        _monitoringService = monitoringService;
    }

    public async Task<DashboardSummaryDto> BuildAsync()
    {
        var employees = (await _employeeService.GetAllAsync()).ToList();
        var departments = (await _departmentService.GetAllAsync()).ToList();
        var workplaces = (await _workplaceService.GetAllAsync()).ToList();
        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var monitoring = (await _monitoringService.GetAllAsync()).ToList();

        return new DashboardSummaryDto
        {
            Employees = employees.Count,
            Departments = departments.Count,
            Workplaces = workplaces.Count,
            ActiveAttestations = attestations.Count(a => a.Status == AttestationStatus.InProgress),
            PassedAttestations = attestations.Count(a => a.Status == AttestationStatus.Passed),
            FailedAttestations = attestations.Count(a => a.Status == AttestationStatus.Failed),
            MonitoringViolations = monitoring.Count(m => m.IsViolation),
            GeneratedAt = DateTime.UtcNow
        };
    }
}
