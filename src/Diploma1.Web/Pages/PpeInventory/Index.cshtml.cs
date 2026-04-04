using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

public class PpeInventoryIndexModel : PagedPageModel
{
    private readonly IPpeInventoryStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly ReportService _reportService;
    private readonly IPpeInventoryUseCaseService _useCase;

    public PpeInventoryIndexModel(
        IPpeInventoryStoreService store,
        IEmployeeService employeeService,
        ReportService reportService,
        IPpeInventoryUseCaseService useCase)
    {
        _store = store;
        _employeeService = employeeService;
        _reportService = reportService;
        _useCase = useCase;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new() { InventoryDate = DateTime.Today };

    public IReadOnlyList<PpeInventoryItem> PlannedItems { get; set; } = Array.Empty<PpeInventoryItem>();
    public IReadOnlyList<PpeInventoryItem> CompletedItems { get; set; } = Array.Empty<PpeInventoryItem>();
    public List<Diploma1.Application.DTO.EmployeeDto> Responsibles { get; set; } = new();
    public List<string> InventoryTypes { get; } = new() { "Обязательная", "Добровольная", "Повторная", "Плановая", "Внеплановая", "Событийная", "Полная", "Выборочная" };

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ResponsibleFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? InventoryTypeFilter { get; set; }

    private const int PageSize = 10;

    public class InputModel
    {
        public string InventoryType { get; set; } = "Плановая";
        public string Department { get; set; } = string.Empty;
        public Guid ResponsibleId { get; set; }
        public DateTime InventoryDate { get; set; }
    }

    public async Task OnGetAsync()
    {
        var all = _store.GetAll()
            .Where(x => (string.IsNullOrWhiteSpace(Search)
                        || x.Department.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || x.ResponsibleName.Contains(Search, StringComparison.OrdinalIgnoreCase))
                       && (string.IsNullOrWhiteSpace(ResponsibleFilter)
                           || x.ResponsibleName.Contains(ResponsibleFilter, StringComparison.OrdinalIgnoreCase))
                       && (string.IsNullOrWhiteSpace(InventoryTypeFilter)
                           || string.Equals(x.InventoryType, InventoryTypeFilter, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var planned = all.Where(x => !x.IsCompleted).ToList();
        var completed = all.Where(x => x.IsCompleted).ToList();

        var paged = ApplyPaging(all, PageSize).Select(x => x.Id).ToHashSet();
        PlannedItems = planned.Where(x => paged.Contains(x.Id)).ToList();
        CompletedItems = completed.Where(x => paged.Contains(x.Id)).ToList();
        Responsibles = (await _employeeService.GetAllAsync())
            .Where(x => x.Role is Role.SafetyEngineer or Role.Administrator)
            .ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        var result = await _useCase.CreateAsync(
            Input.InventoryType,
            Input.Department,
            Input.ResponsibleId,
            Input.InventoryDate);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось сохранить инвентаризацию.");
            await OnGetAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        var currentEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
        var result = _useCase.Delete(id, currentEmail, User.IsInRole("Administrator"));
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось удалить инвентаризацию.");
            await OnGetAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public IActionResult OnGetReportWord()
    {
        var file = _reportService.GeneratePpeInventoryWordReport(_store.GetAll().ToList());
        return File(file, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "Отчет_инвентаризация_СИЗ.docx");
    }

    public IActionResult OnGetReportExcel()
    {
        var file = _reportService.GeneratePpeInventoryExcelReport(_store.GetAll().ToList());
        return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Отчет_инвентаризация_СИЗ.xlsx");
    }
}
