using Diploma1.Web.Services;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class CertificatesIndexModel : PagedPageModel
{
    private readonly ICertificateStoreService _store;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICertificateUseCaseService _useCase;

    public CertificatesIndexModel(ICertificateStoreService store, UserManager<ApplicationUser> userManager, ICertificateUseCaseService useCase)
    {
        _store = store;
        _userManager = userManager;
        _useCase = useCase;
    }

    [BindProperty]
    public CertificateInput Input { get; set; } = new();

    [BindProperty]
    public IFormFile? Upload { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    private const int PageSize = 10;

    public IReadOnlyList<CertificateItem> Items { get; set; } = Array.Empty<CertificateItem>();

    public class CertificateInput
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Comment { get; set; } = string.Empty;
        public DateTime? ExpiryDate { get; set; }
    }

    public async Task OnGetAsync()
    {
        Items = await GetItemsForCurrentUserAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.IsInRole("Doctor"))
            return Forbid();

        if (!ModelState.IsValid)
        {
            Items = await GetItemsForCurrentUserAsync();
            return Page();
        }

        if (Upload is null || Upload.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Необходимо прикрепить файл справки.");
            Items = await GetItemsForCurrentUserAsync();
            return Page();
        }

        byte[] content = Array.Empty<byte>();
        var fileName = string.Empty;
        var contentType = string.Empty;
        if (Upload is { Length: > 0 })
        {
            await using var ms = new MemoryStream();
            await Upload.CopyToAsync(ms);
            content = ms.ToArray();
            fileName = Upload.FileName;
            contentType = Upload.ContentType;
        }

        var result = await _useCase.SubmitAsync(
            User.Identity?.Name ?? "unknown",
            (await _userManager.GetUserAsync(User))?.Email ?? string.Empty,
            Input.Title,
            Input.Comment,
            Input.ExpiryDate,
            fileName,
            contentType,
            content);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось отправить справку.");
            Items = await GetItemsForCurrentUserAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        var currentEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
        var canDeleteAny = User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer") || User.IsInRole("Doctor");
        var result = await _useCase.DeleteAsync(id, currentEmail, canDeleteAny);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось удалить справку.");
            Items = await GetItemsForCurrentUserAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostApproveAsync(Guid id)
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        var result = await _useCase.ApproveAsync(id);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось подтвердить справку.");
            Items = await GetItemsForCurrentUserAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnGetDownload(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null || item.FileContent.Length == 0)
            return NotFound();

        var canReadAny = User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer") || User.IsInRole("Doctor");
        var currentEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
        if (!canReadAny && !string.Equals(item.EmployeeEmail, currentEmail, StringComparison.OrdinalIgnoreCase))
            return Forbid();

        return File(item.FileContent, string.IsNullOrWhiteSpace(item.ContentType) ? "application/octet-stream" : item.ContentType, item.FileName);
    }

    private async Task<IReadOnlyList<CertificateItem>> GetItemsForCurrentUserAsync()
    {
        var all = _store.GetAll();
        var canReadAny = User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer") || User.IsInRole("Doctor");
        if (!canReadAny)
        {
            var currentEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty;
            all = all.Where(x => string.Equals(x.EmployeeEmail, currentEmail, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        all = all
            .Where(x => (string.IsNullOrWhiteSpace(Search)
                        || x.Title.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || x.Comment.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || x.EmployeeUserName.Contains(Search, StringComparison.OrdinalIgnoreCase))
                       && (string.IsNullOrWhiteSpace(StatusFilter)
                           || string.Equals(x.Status, StatusFilter, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        all = ApplyPaging(all, PageSize);

        return all;
    }
}
