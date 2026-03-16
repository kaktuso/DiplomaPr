using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

public class WorkplacesIndexModel : PagedPageModel
{
    private readonly IWorkplaceService _workplaceService;
    private readonly IDepartmentService _departmentService;

    public WorkplacesIndexModel(IWorkplaceService workplaceService, IDepartmentService departmentService)
    {
        _workplaceService = workplaceService;
        _departmentService = departmentService;
    }

    public List<WorkplaceRow> Workplaces { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? DepartmentFilter { get; set; }

    private const int PageSize = 10;

    public class WorkplaceRow
    {
        public WorkplaceDto Workplace { get; set; } = new();
        public string DepartmentName { get; set; } = "-";
    }

    public async Task OnGetAsync()
    {
        var workplaces = (await _workplaceService.GetAllAsync()).ToList();
        var departments = (await _departmentService.GetAllAsync()).ToDictionary(x => x.Id, x => x.Name);

        workplaces = workplaces
            .Where(w => (string.IsNullOrWhiteSpace(Search) || w.Name.Contains(Search, StringComparison.OrdinalIgnoreCase))
                        && (string.IsNullOrWhiteSpace(DepartmentFilter)
                            || (departments.TryGetValue(w.DepartmentId, out var depName)
                                && string.Equals(depName, DepartmentFilter, StringComparison.OrdinalIgnoreCase))))
            .ToList();

        workplaces = ApplyPaging(workplaces, PageSize);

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
