using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditDepartmentModel : PageModel
{
    private readonly IDepartmentService _departmentService;

    public EditDepartmentModel(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [BindProperty]
    public DepartmentDto Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        var dto = await _departmentService.GetByIdAsync(id);
        if (dto is null) return RedirectToPage("/Departments/Index");
        Input = dto;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        if (string.IsNullOrWhiteSpace(Input.Name))
            ModelState.AddModelError("Input.Name", "Введите название отдела.");

        var all = (await _departmentService.GetAllAsync()).ToList();
        if (all.Any(x => x.Id != Input.Id && string.Equals(x.Name, Input.Name, StringComparison.OrdinalIgnoreCase)))
            ModelState.AddModelError("Input.Name", "Отдел с таким названием уже существует.");

        if (!ModelState.IsValid)
            return Page();

        await _departmentService.UpdateAsync(Input);
        return RedirectToPage("/Departments/Index");
    }
}
