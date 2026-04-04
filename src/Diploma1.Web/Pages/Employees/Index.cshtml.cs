using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;

public class EmployeesModel : PagedPageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;

    public EmployeesModel(IEmployeeService employeeService, IDepartmentService departmentService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
    }

    public List<EmployeeRow> Employees { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? RoleFilter { get; set; }

    private const int PageSize = 10;

    public class EmployeeRow
    {
        public EmployeeDto Employee { get; set; } = new();
        public string DepartmentName { get; set; } = "-";
    }

    public async Task OnGetAsync()
    {
        var employees = (await _employeeService.GetAllAsync()).ToList();
        var departments = (await _departmentService.GetAllAsync()).ToDictionary(x => x.Id, x => x.Name);

        employees = employees
            .Where(e => (string.IsNullOrWhiteSpace(Search)
                         || ($"{e.FirstName} {e.LastName}").Contains(Search, StringComparison.OrdinalIgnoreCase)
                         || e.Email.Contains(Search, StringComparison.OrdinalIgnoreCase)
                         || e.Position.Contains(Search, StringComparison.OrdinalIgnoreCase))
                        && (string.IsNullOrWhiteSpace(RoleFilter)
                            || string.Equals(e.Role.ToString(), RoleFilter, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        employees = ApplyPaging(employees, PageSize);

        Employees = employees.Select(e => new EmployeeRow
        {
            Employee = e,
            DepartmentName = departments.TryGetValue(e.DepartmentId, out var dep) ? dep : "-"
        }).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        await _employeeService.DeleteAsync(id);
        return RedirectToPage();
    }
}
