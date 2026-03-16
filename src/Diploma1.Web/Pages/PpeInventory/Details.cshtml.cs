using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

public class PpeInventoryDetailsModel : PageModel
{
    private readonly IPpeInventoryStoreService _store;
    private readonly IPpeInventoryUseCaseService _useCase;

    public PpeInventoryDetailsModel(IPpeInventoryStoreService store, IPpeInventoryUseCaseService useCase)
    {
        _store = store;
        _useCase = useCase;
    }

    public PpeInventoryItem? Item { get; set; }

    [BindProperty]
    public List<bool> ChecklistStates { get; set; } = new();

    [BindProperty]
    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int TotalItems { get; set; }

    [BindProperty]
    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int DefectiveItems { get; set; }

    [BindProperty]
    public string Conclusion { get; set; } = string.Empty;

    public bool CanManageChecklist { get; set; }

    public IActionResult OnGet(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return NotFound();

        Item = item;
        ChecklistStates = item.Checklist.Select(x => x.IsDone).ToList();
        TotalItems = item.TotalItems;
        DefectiveItems = item.DefectiveItems;
        Conclusion = item.Conclusion;

        var currentEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
        CanManageChecklist = string.Equals(item.ResponsibleEmail, currentEmail, StringComparison.OrdinalIgnoreCase)
                             || User.IsInRole("Administrator");

        return Page();
    }

    public async Task<IActionResult> OnPostChecklistAsync(Guid id)
    {
        if (TotalItems < 0)
            ModelState.AddModelError(nameof(TotalItems), "Количество не может быть отрицательным.");
        if (DefectiveItems < 0)
            ModelState.AddModelError(nameof(DefectiveItems), "Количество не может быть отрицательным.");

        if (!ModelState.IsValid)
            return OnGet(id);

        var currentEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
        var result = await _useCase.UpdateProgressAsync(
            id,
            ChecklistStates,
            TotalItems,
            DefectiveItems,
            Conclusion,
            currentEmail,
            User.IsInRole("Administrator"));
        if (!result.IsSuccess)
            return BadRequest(result.Error ?? "Не удалось обновить чек-лист.");

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostConfirmAsync(Guid id)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
        var userName = User.Identity?.Name ?? email;

        var result = await _useCase.ConfirmParticipationAsync(id, userName, email);
        if (!result.IsSuccess)
            return BadRequest(result.Error ?? "Не удалось подтвердить участие.");

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id)
    {
        var currentEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? string.Empty;
        var result = await _useCase.CompleteAsync(id, currentEmail, User.Identity?.Name ?? currentEmail, User.IsInRole("Administrator"));
        if (!result.IsSuccess)
            return BadRequest(result.Error ?? "Не удалось завершить инвентаризацию.");

        return RedirectToPage(new { id });
    }
}
