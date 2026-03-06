using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;

public class CreateDepartmentModel : PageModel
{
    private readonly IDepartmentService _departmentService;
    public CreateDepartmentModel(IDepartmentService departmentService) => _departmentService = departmentService;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        public string Name { get; set; } = "";
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var dto = new DepartmentDto { Name = Input.Name };
        await _departmentService.CreateAsync(dto);
        return RedirectToPage("/Departments/Index");
    }
}
