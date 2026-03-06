using Diploma1.Web.Services;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class BriefingsIndexModel : PageModel
{
    private readonly BriefingStoreService _store;
    private readonly IDepartmentService _departmentService;
    private readonly IEmployeeService _employeeService;
    private readonly NotificationService _notificationService;
    private readonly ReportService _reportService;
    private readonly UserManager<ApplicationUser> _userManager;

    public BriefingsIndexModel(
        BriefingStoreService store,
        IDepartmentService departmentService,
        IEmployeeService employeeService,
        NotificationService notificationService,
        ReportService reportService,
        UserManager<ApplicationUser> userManager)
    {
        _store = store;
        _departmentService = departmentService;
        _employeeService = employeeService;
        _notificationService = notificationService;
        _reportService = reportService;
        _userManager = userManager;
    }

    [BindProperty]
    public BriefingInput Input { get; set; } = new() { Date = DateTime.Today.AddDays(1) };

    public IReadOnlyList<BriefingItem> PlannedItems { get; set; } = Array.Empty<BriefingItem>();
    public IReadOnlyList<BriefingItem> CompletedItems { get; set; } = Array.Empty<BriefingItem>();
    public List<DepartmentDto> Departments { get; set; } = new();
    public List<EmployeeDto> Engineers { get; set; } = new();
    public string CurrentUserEmail { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? DepartmentFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ResponsibleFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool OnlyRisk { get; set; }

    public class BriefingInput
    {
        [Required]
        public string Title { get; set; } = string.Empty;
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
            && (!OnlyRisk || IsRiskBriefing(x)))
            .ToList();

        PlannedItems = filtered.Where(x => !x.IsCompleted).ToList();
        CompletedItems = filtered.Where(x => x.IsCompleted).ToList();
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

        var allEmployees = (await _employeeService.GetAllAsync()).ToList();
        var instructor = allEmployees.FirstOrDefault(x => x.Id == Input.InstructorId);
        var instructorName = instructor is null ? "-" : $"{instructor.FirstName} {instructor.LastName}";
        var instructorEmail = instructor?.Email ?? string.Empty;

        _store.Add(new BriefingItem
        {
            Title = Input.Title,
            Department = Input.Department,
            Date = Input.Date,
            Instructor = instructorName,
            InstructorEmail = instructorEmail
        });

        var departments = (await _departmentService.GetAllAsync()).ToList();
        var selectedDepartmentId = departments
            .FirstOrDefault(d => string.Equals(d.Name, Input.Department, StringComparison.OrdinalIgnoreCase))?.Id;

        var targets = (await _employeeService.GetAllAsync())
            .Where(x => !selectedDepartmentId.HasValue || x.DepartmentId == selectedDepartmentId.Value)
            .Select(x => x.Email)
            .Distinct()
            .ToList();

        foreach (var email in targets)
        {
            await _notificationService.SendAsync(email, "Назначен инструктаж",
                $"Назначен инструктаж '{Input.Title}' на {Input.Date:dd.MM.yyyy}. Ответственный: {instructorName}.");
        }

        if (!string.IsNullOrWhiteSpace(instructorEmail))
        {
            await _notificationService.SendAsync(instructorEmail, "Вы назначены ответственным за инструктаж",
                $"Вы назначены ответственным за инструктаж '{Input.Title}' на {Input.Date:dd.MM.yyyy}.");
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
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);
        var currentEmail = currentUser?.Email ?? string.Empty;

        var canComplete = string.Equals(item.InstructorEmail, currentEmail, StringComparison.OrdinalIgnoreCase)
                          || User.IsInRole("Administrator");
        if (!canComplete)
            return Forbid();

        _store.Complete(id, User.Identity?.Name ?? currentEmail);

        var targets = (await _employeeService.GetAllAsync())
            .Where(e => string.Equals(e.Email, item.InstructorEmail, StringComparison.OrdinalIgnoreCase)
                        || e.Role == Role.Administrator)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        await _notificationService.SendBulkAsync(targets,
            "Инструктаж завершен",
            $"Инструктаж '{item.Title}' завершен. Ответственный: {item.Instructor}. Дата: {DateTime.Now:dd.MM.yyyy HH:mm}.");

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
