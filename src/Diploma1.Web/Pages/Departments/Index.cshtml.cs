using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;

public class DepartmentsIndexModel : PageModel
{
    private readonly IDepartmentService _departmentService;
    public DepartmentsIndexModel(IDepartmentService departmentService) => _departmentService = departmentService;

    public List<DepartmentDto> Departments { get; set; } = new();

    public async Task OnGetAsync()
    {
        Departments = (await _departmentService.GetAllAsync()).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        await _departmentService.DeleteAsync(id);
        return RedirectToPage();
    }
}
