using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

public class MonitoringIndexModel : PageModel
{
    private readonly IMonitoringService _monitoringService;
    private readonly IEmployeeService _employeeService;
    private readonly IWorkplaceService _workplaceService;
    private readonly IDepartmentService _departmentService;

    public MonitoringIndexModel(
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

    public List<Row> Records { get; set; } = new();

    public class Row
    {
        public DateTime Date { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Workplace { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double Illumination { get; set; }
        public double Noise { get; set; }
        public double Humidity { get; set; }
        public bool IsViolation { get; set; }
        public string? ViolationDescription { get; set; }
    }

    public async Task OnGetAsync()
    {
        var records = (await _monitoringService.GetAllAsync()).OrderByDescending(x => x.Date).ToList();
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id);
        var workplaces = (await _workplaceService.GetAllAsync()).ToDictionary(x => x.Id);
        var departments = (await _departmentService.GetAllAsync()).ToDictionary(x => x.Id);

        Records = records.Select(r =>
        {
            employees.TryGetValue(r.EmployeeId, out var e);
            var workplaceName = e != null && workplaces.TryGetValue(e.WorkplaceId, out var wp) ? wp.Name : "-";
            var departmentName = e != null && departments.TryGetValue(e.DepartmentId, out var dep) ? dep.Name : "-";
            return new Row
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
