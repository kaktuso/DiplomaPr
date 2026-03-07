using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class BriefingDetailsModel : PageModel
{
    private readonly IBriefingStoreService _store;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBriefingUseCaseService _useCase;

    public BriefingDetailsModel(
        IBriefingStoreService store,
        UserManager<ApplicationUser> userManager,
        IBriefingUseCaseService useCase)
    {
        _store = store;
        _userManager = userManager;
        _useCase = useCase;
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
        var currentEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
        var result = await _useCase.UpdateChecklistAsync(id, ChecklistStates, currentEmail, User.IsInRole("Administrator"));
        if (!result.IsSuccess)
            return BadRequest(result.Error ?? "Не удалось обновить чек-лист.");

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostConfirmAsync(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var email = currentUser?.Email ?? string.Empty;
        var userName = User.Identity?.Name ?? email;

        if (string.IsNullOrWhiteSpace(email))
            return Forbid();

        var result = await _useCase.ConfirmParticipationAsync(id, userName, email);
        if (!result.IsSuccess)
            return BadRequest(result.Error ?? "Не удалось подтвердить участие.");

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var currentEmail = currentUser?.Email ?? string.Empty;

        var result = await _useCase.CompleteAsync(id, currentEmail, User.Identity?.Name ?? currentEmail, User.IsInRole("Administrator"));
        if (!result.IsSuccess)
            return BadRequest(result.Error ?? "Не удалось завершить инструктаж.");

        return RedirectToPage(new { id });
    }
}
