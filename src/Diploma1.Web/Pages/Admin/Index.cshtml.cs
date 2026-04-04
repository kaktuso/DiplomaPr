using Diploma1.Application.Audit;
using Diploma1.Application.Interfaces;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Diploma1.Web.Pages.Admin;

[Authorize(Roles = "Administrator")]
public class IndexModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IAttestationService _attestationService;
    private readonly IAuditService _auditService;

    public IndexModel(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        IAttestationService attestationService,
        IAuditService auditService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _attestationService = attestationService;
        _auditService = auditService;
    }

    public int EmployeeCount { get; set; }
    public int DepartmentCount { get; set; }
    public int AttestationCount { get; set; }
    public int AuditEntryCount { get; set; }
    public List<AuditEntry> RecentAuditEntries { get; set; } = new();

    public async Task OnGetAsync()
    {
        EmployeeCount = (await _employeeService.GetAllAsync()).Count();
        DepartmentCount = (await _departmentService.GetAllAsync()).Count();
        AttestationCount = (await _attestationService.GetAllAsync()).Count();
        AuditEntryCount = _auditService.GetTotalCount();

        RecentAuditEntries = _auditService.GetAll()
            .OrderByDescending(e => e.Timestamp)
            .Take(10)
            .ToList();
    }
}
