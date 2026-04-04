using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;
using System.ComponentModel.DataAnnotations;

public class CreateDepartmentModel : PageModel
{
    private readonly IDepartmentService _departmentService;
    public CreateDepartmentModel(IDepartmentService departmentService) => _departmentService = departmentService;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Введите название отдела")]
        public string Name { get; set; } = "";
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var all = (await _departmentService.GetAllAsync()).ToList();
        if (all.Any(x => string.Equals(x.Name, Input.Name, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError("Input.Name", "Отдел с таким названием уже существует.");
            return Page();
        }

        var dto = new DepartmentDto { Name = Input.Name };
        await _departmentService.CreateAsync(dto);
        return RedirectToPage("/Departments/Index");
    }
}
