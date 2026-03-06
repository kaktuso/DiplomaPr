using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class BriefingDetailsModel : PageModel
{
    private readonly BriefingStoreService _store;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmployeeService _employeeService;
    private readonly NotificationService _notificationService;

    public BriefingDetailsModel(
        BriefingStoreService store,
        UserManager<ApplicationUser> userManager,
        IEmployeeService employeeService,
        NotificationService notificationService)
    {
        _store = store;
        _userManager = userManager;
        _employeeService = employeeService;
        _notificationService = notificationService;
    }

    public BriefingItem? Item { get; set; }

    [BindProperty]
    public List<bool> ChecklistStates { get; set; } = new();

    public bool CanManageChecklist { get; set; }
    public bool CanGenerateReport { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null) return NotFound();

        Item = item;
        ChecklistStates = item.Checklist.Select(x => x.IsDone).ToList();

        var currentEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
        CanManageChecklist = string.Equals(item.InstructorEmail, currentEmail, StringComparison.OrdinalIgnoreCase)
                             || User.IsInRole("Administrator");
        CanGenerateReport = string.Equals(item.InstructorEmail, currentEmail, StringComparison.OrdinalIgnoreCase);

        return Page();
    }

    public async Task<IActionResult> OnPostChecklistAsync(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null) return NotFound();

        var currentEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
        var canManage = string.Equals(item.InstructorEmail, currentEmail, StringComparison.OrdinalIgnoreCase)
                        || User.IsInRole("Administrator");
        if (!canManage) return Forbid();

        _store.UpdateChecklist(id, ChecklistStates);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostConfirmAsync(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var email = currentUser?.Email ?? string.Empty;
        var userName = User.Identity?.Name ?? email;

        if (string.IsNullOrWhiteSpace(email))
            return Forbid();

        _store.ConfirmParticipation(id, userName, email);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null) return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);
        var currentEmail = currentUser?.Email ?? string.Empty;

        var canComplete = string.Equals(item.InstructorEmail, currentEmail, StringComparison.OrdinalIgnoreCase)
                          || User.IsInRole("Administrator");
        if (!canComplete) return Forbid();

        var allDone = item.Checklist.All(x => x.IsDone);
        if (!allDone)
            return BadRequest("Нельзя завершить инструктаж: чек-лист не заполнен полностью.");

        _store.Complete(id, User.Identity?.Name ?? currentEmail);

        var targets = (await _employeeService.GetAllAsync())
            .Where(e => e.Role is Role.Administrator or Role.SafetyEngineer)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        await _notificationService.SendBulkAsync(targets,
            "Инструктаж завершен",
            $"Инструктаж '{item.Title}' завершен ответственным {item.Instructor}. Подтверждений участия: {item.Confirmations.Count}.");

        return RedirectToPage(new { id });
    }
}
