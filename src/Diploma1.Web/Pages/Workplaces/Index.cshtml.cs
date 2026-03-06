using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

public class WorkplacesIndexModel : PageModel
{
    private readonly IWorkplaceService _workplaceService;
    private readonly IDepartmentService _departmentService;

    public WorkplacesIndexModel(IWorkplaceService workplaceService, IDepartmentService departmentService)
    {
        _workplaceService = workplaceService;
        _departmentService = departmentService;
    }

    public List<WorkplaceRow> Workplaces { get; set; } = new();

    public class WorkplaceRow
    {
        public WorkplaceDto Workplace { get; set; } = new();
        public string DepartmentName { get; set; } = "-";
    }

    public async Task OnGetAsync()
    {
        var workplaces = (await _workplaceService.GetAllAsync()).ToList();
        var departments = (await _departmentService.GetAllAsync()).ToDictionary(x => x.Id, x => x.Name);

        Workplaces = workplaces.Select(w => new WorkplaceRow
        {
            Workplace = w,
            DepartmentName = departments.TryGetValue(w.DepartmentId, out var dep) ? dep : "-"
        }).ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        await _workplaceService.DeleteAsync(id);
        return RedirectToPage();
    }
}
