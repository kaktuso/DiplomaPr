using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DocumentsIndexModel : PagedPageModel
{
    private readonly IDocumentStoreService _store;
    private readonly IDocumentUseCaseService _useCase;

    public DocumentsIndexModel(IDocumentStoreService store, IDocumentUseCaseService useCase)
    {
        _store = store;
        _useCase = useCase;
    }

    [BindProperty]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    public IFormFile? Upload { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    private const int PageSize = 10;

    public IReadOnlyList<RegulatoryDocumentItem> Items { get; set; } = Array.Empty<RegulatoryDocumentItem>();

    public void OnGet()
    {
        var all = _store.GetAll()
            .Where(x => string.IsNullOrWhiteSpace(Search)
                        || x.Title.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || x.FileName.Contains(Search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Items = ApplyPaging(all, PageSize);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        if (Upload is null || Upload.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Выберите PDF-файл для загрузки.");
            OnGet();
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Title))
        {
            ModelState.AddModelError(nameof(Title), "Введите название документа.");
            OnGet();
            return Page();
        }

        var all = _store.GetAll();
        if (all.Any(x => string.Equals(x.Title, Title, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(Title), "Документ с таким названием уже существует.");
            OnGet();
            return Page();
        }

        await using var ms = new MemoryStream();
        await Upload.CopyToAsync(ms);

        var result = await _useCase.UploadAsync(Title, Upload.FileName, Upload.ContentType, ms.ToArray());
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось загрузить документ.");
            OnGet();
            return Page();
        }

        return RedirectToPage();
    }

    public IActionResult OnGetDownload(Guid id)
    {
        var doc = _store.Get(id);
        if (doc is null) return NotFound();
        return File(doc.Content, doc.ContentType, doc.FileName);
    }

    public IActionResult OnPostDelete(Guid id)
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        var result = _useCase.Delete(id);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось удалить документ.");
            OnGet();
            return Page();
        }

        return RedirectToPage();
    }
}
