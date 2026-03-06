using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class CreateWorkplaceModel : PageModel
{
    private readonly IWorkplaceService _workplaceService;
    private readonly IDepartmentService _departmentService;

    public CreateWorkplaceModel(IWorkplaceService workplaceService, IDepartmentService departmentService)
    {
        _workplaceService = workplaceService;
        _departmentService = departmentService;
    }

    [BindProperty]
    public WorkplaceDto Input { get; set; } = new();
    public List<DepartmentDto> Departments { get; set; } = new();
    public List<SelectListItem> WorkplaceTypes { get; set; } = new();

    public async Task OnGetAsync()
    {
        if (!User.IsInRole("Administrator"))
            return;

        Departments = (await _departmentService.GetAllAsync()).ToList();
        WorkplaceTypes = Enum.GetValues<WorkplaceType>()
            .Select(x => new SelectListItem(x.ToString(), x.ToString()))
            .ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        await _workplaceService.CreateAsync(Input);
        return RedirectToPage("/Workplaces/Index");
    }
}
