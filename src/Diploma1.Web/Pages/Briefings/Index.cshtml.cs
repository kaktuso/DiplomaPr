using Diploma1.Web.Services;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class BriefingsIndexModel : PagedPageModel
{
    private readonly IBriefingStoreService _store;
    private readonly IDepartmentService _departmentService;
    private readonly IEmployeeService _employeeService;
    private readonly ReportService _reportService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBriefingUseCaseService _useCase;

    public BriefingsIndexModel(
        IBriefingStoreService store,
        IDepartmentService departmentService,
        IEmployeeService employeeService,
        ReportService reportService,
        UserManager<ApplicationUser> userManager,
        IBriefingUseCaseService useCase)
    {
        _store = store;
        _departmentService = departmentService;
        _employeeService = employeeService;
        _reportService = reportService;
        _userManager = userManager;
        _useCase = useCase;
    }

    [BindProperty]
    public BriefingInput Input { get; set; } = new() { Date = DateTime.Today.AddDays(1) };

    public IReadOnlyList<BriefingItem> PlannedItems { get; set; } = Array.Empty<BriefingItem>();
    public IReadOnlyList<BriefingItem> CompletedItems { get; set; } = Array.Empty<BriefingItem>();
    public List<DepartmentDto> Departments { get; set; } = new();
    public List<EmployeeDto> Engineers { get; set; } = new();
    public List<string> BriefingTypes { get; } = new() { "Первичный", "Целевой", "Повторный", "Внеплановый", "Вводный" };
    public string CurrentUserEmail { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? DepartmentFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ResponsibleFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? BriefingTypeFilter { get; set; }

    private const int PageSize = 10;

    public class BriefingInput
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string BriefingType { get; set; } = "Вводный";
        [Required]
        public string Department { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        [Required]
        public Guid InstructorId { get; set; }
    }

    public async Task OnGetAsync()
    {
        CurrentUserEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
        var all = _store.GetAll();

        var filtered = all.Where(x =>
            (string.IsNullOrWhiteSpace(Search)
             || x.Title.Contains(Search, StringComparison.OrdinalIgnoreCase)
             || x.Department.Contains(Search, StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(DepartmentFilter)
                || string.Equals(x.Department, DepartmentFilter, StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(ResponsibleFilter)
                || x.Instructor.Contains(ResponsibleFilter, StringComparison.OrdinalIgnoreCase))
            && (string.IsNullOrWhiteSpace(BriefingTypeFilter)
                || string.Equals(x.BriefingType, BriefingTypeFilter, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var planned = filtered.Where(x => !x.IsCompleted).ToList();
        var completed = filtered.Where(x => x.IsCompleted).ToList();

        var paged = ApplyPaging(filtered, PageSize).Select(x => x.Id).ToHashSet();
        PlannedItems = planned.Where(x => paged.Contains(x.Id)).ToList();
        CompletedItems = completed.Where(x => paged.Contains(x.Id)).ToList();
        Departments = (await _departmentService.GetAllAsync()).ToList();
        Engineers = (await _employeeService.GetAllAsync())
            .Where(x => x.Role == Role.SafetyEngineer || x.Role == Role.Administrator)
            .ToList();
    }

    public async Task<IActionResult> OnGetExportCompletedAsync()
    {
        await OnGetAsync();
        var bytes = _reportService.GenerateBriefingsExcelReport(CompletedItems.ToList());
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"CompletedBriefings_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var result = await _useCase.AssignAsync(Input.Title, Input.BriefingType, Input.Department, Input.Date, Input.InstructorId);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось назначить инструктаж.");
            await OnGetAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnGetReportAsync(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return NotFound();

        var currentEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
        if (!string.Equals(item.InstructorEmail, currentEmail, StringComparison.OrdinalIgnoreCase))
            return Forbid();

        if (!item.IsCompleted)
            return BadRequest("Отчёт доступен только после завершения инструктажа.");

        var bytes = _reportService.GenerateBriefingWordReport(new BriefingReportData
        {
            Title = item.Title,
            Department = item.Department,
            Date = item.Date,
            Instructor = item.Instructor,
            CompletedAt = item.CompletedAt,
            CompletedBy = item.CompletedBy
        });

        return File(bytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            $"BriefingReport_{item.Date:yyyyMMdd}_{item.Id}.docx");
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var currentEmail = currentUser?.Email ?? string.Empty;

        var result = await _useCase.CompleteAsync(id, currentEmail, User.Identity?.Name ?? currentEmail, User.IsInRole("Administrator"));
        if (!result.IsSuccess)
            return BadRequest(result.Error ?? "Не удалось завершить инструктаж.");

        return RedirectToPage();
    }

    public IActionResult OnPostDelete(Guid id)
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        _store.Delete(id);
        return RedirectToPage();
    }

    public bool IsRiskBriefing(BriefingItem briefing)
        => !briefing.IsCompleted && (briefing.Date.Date <= DateTime.Today || briefing.Checklist.Any(c => !c.IsDone));
}
