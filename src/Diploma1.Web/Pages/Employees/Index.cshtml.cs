using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;

public class EmployeesModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;

    public EmployeesModel(IEmployeeService employeeService, IDepartmentService departmentService)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
    }

    public List<EmployeeRow> Employees { get; set; } = new();

    public class EmployeeRow
    {
        public EmployeeDto Employee { get; set; } = new();
        public string DepartmentName { get; set; } = "-";
    }

    public async Task OnGetAsync()
    {
        var employees = (await _employeeService.GetAllAsync()).ToList();
        var departments = (await _departmentService.GetAllAsync()).ToDictionary(x => x.Id, x => x.Name);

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
