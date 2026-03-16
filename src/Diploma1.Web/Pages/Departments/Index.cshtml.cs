using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;

public class DepartmentsIndexModel : PagedPageModel
{
    private readonly IDepartmentService _departmentService;
    public DepartmentsIndexModel(IDepartmentService departmentService) => _departmentService = departmentService;

    public List<DepartmentDto> Departments { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    private const int PageSize = 10;

    public async Task OnGetAsync()
    {
        var all = (await _departmentService.GetAllAsync())
            .Where(x => string.IsNullOrWhiteSpace(Search) || x.Name.Contains(Search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Departments = ApplyPaging(all, PageSize);
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        await _departmentService.DeleteAsync(id);
        return RedirectToPage();
    }
}
