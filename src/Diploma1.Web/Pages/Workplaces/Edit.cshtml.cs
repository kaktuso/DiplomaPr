using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditWorkplaceModel : PageModel
{
    private readonly IWorkplaceService _workplaceService;
    private readonly IDepartmentService _departmentService;

    public EditWorkplaceModel(IWorkplaceService workplaceService, IDepartmentService departmentService)
    {
        _workplaceService = workplaceService;
        _departmentService = departmentService;
    }

    [BindProperty]
    public WorkplaceDto Input { get; set; } = new();
    public List<DepartmentDto> Departments { get; set; } = new();
    public List<SelectListItem> WorkplaceTypes { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        var dto = await _workplaceService.GetByIdAsync(id);
        if (dto is null) return RedirectToPage("/Workplaces/Index");

        Input = dto;
        Departments = (await _departmentService.GetAllAsync()).ToList();
        WorkplaceTypes = Enum.GetValues<WorkplaceType>()
            .Select(x => new SelectListItem(x.ToString(), x.ToString()))
            .ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        await _workplaceService.UpdateAsync(Input);
        return RedirectToPage("/Workplaces/Index");
    }
}
