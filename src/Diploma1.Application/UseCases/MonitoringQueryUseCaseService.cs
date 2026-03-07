using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

namespace Diploma1.Application.UseCases;

public class MonitoringQueryUseCaseService : IMonitoringQueryUseCaseService
{
    private readonly IMonitoringService _monitoringService;
    private readonly IEmployeeService _employeeService;
    private readonly IWorkplaceService _workplaceService;
    private readonly IDepartmentService _departmentService;

    public MonitoringQueryUseCaseService(
        IMonitoringService monitoringService,
        IEmployeeService employeeService,
        IWorkplaceService workplaceService,
        IDepartmentService departmentService)
    {
        _monitoringService = monitoringService;
        _employeeService = employeeService;
        _workplaceService = workplaceService;
        _departmentService = departmentService;
    }

    public async Task<IReadOnlyList<MonitoringRowDto>> GetRowsAsync()
    {
        var records = (await _monitoringService.GetAllAsync()).OrderByDescending(x => x.Date).ToList();
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id);
        var workplaces = (await _workplaceService.GetAllAsync()).ToDictionary(x => x.Id);
        var departments = (await _departmentService.GetAllAsync()).ToDictionary(x => x.Id);

        return records.Select(r =>
        {
            employees.TryGetValue(r.EmployeeId, out var e);
            var workplaceName = e != null && workplaces.TryGetValue(e.WorkplaceId, out var wp) ? wp.Name : "-";
            var departmentName = e != null && departments.TryGetValue(e.DepartmentId, out var dep) ? dep.Name : "-";
            return new MonitoringRowDto
            {
                Date = r.Date,
                FullName = e != null ? $"{e.FirstName} {e.LastName}" : r.EmployeeId.ToString(),
                Position = e?.Position ?? "-",
                Workplace = workplaceName,
                Department = departmentName,
                Temperature = r.Temperature,
                Illumination = r.Illumination,
                Noise = r.Noise,
                Humidity = r.Humidity,
                IsViolation = r.IsViolation,
                ViolationDescription = r.ViolationDescription
            };
        }).ToList();
    }
}
