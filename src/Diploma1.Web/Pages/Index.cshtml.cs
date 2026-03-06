using Diploma1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IAttestationService _attestationService;
    private readonly IMonitoringService _monitoringService;

    public IndexModel(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        IAttestationService attestationService,
        IMonitoringService monitoringService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _attestationService = attestationService;
        _monitoringService = monitoringService;
    }

    public int EmployeeCount { get; private set; }
    public int DepartmentCount { get; private set; }
    public int ActiveAttestationCount { get; private set; }
    public int ViolationsCount { get; private set; }

    public async Task OnGetAsync()
    {
        EmployeeCount = (await _employeeService.GetAllAsync()).Count();
        DepartmentCount = (await _departmentService.GetAllAsync()).Count();
        ActiveAttestationCount = (await _attestationService.GetAllAsync()).Count(x => x.Status == Diploma1.Domain.Enums.AttestationStatus.InProgress);
        ViolationsCount = (await _monitoringService.GetAllAsync()).Count(x => x.IsViolation);
    }
}
