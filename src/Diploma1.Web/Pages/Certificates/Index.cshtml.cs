using Diploma1.Web.Services;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class CertificatesIndexModel : PageModel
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

    public IReadOnlyList<CertificateItem> Items { get; set; } = Array.Empty<CertificateItem>();

    public class CertificateInput
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Comment { get; set; } = string.Empty;
        public DateTime? ExpiryDate { get; set; }
    }

    public void OnGet()
    {
        Items = _store.GetAll();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer"))
            return Forbid();

        if (!ModelState.IsValid)
        {
            Items = _store.GetAll();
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
            Items = _store.GetAll();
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
            Items = _store.GetAll();
            return Page();
        }

        return RedirectToPage();
    }

    public IActionResult OnGetDownload(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null || item.FileContent.Length == 0)
            return NotFound();

        return File(item.FileContent, string.IsNullOrWhiteSpace(item.ContentType) ? "application/octet-stream" : item.ContentType, item.FileName);
    }
}
