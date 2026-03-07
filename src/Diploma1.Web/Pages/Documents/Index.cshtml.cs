using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DocumentsIndexModel : PageModel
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

    public IReadOnlyList<RegulatoryDocumentItem> Items { get; set; } = Array.Empty<RegulatoryDocumentItem>();

    public void OnGet()
    {
        Items = _store.GetAll();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        if (Upload is null || Upload.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Выберите PDF-файл для загрузки.");
            Items = _store.GetAll();
            return Page();
        }

        await using var ms = new MemoryStream();
        await Upload.CopyToAsync(ms);

        var result = await _useCase.UploadAsync(Title, Upload.FileName, Upload.ContentType, ms.ToArray());
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось загрузить документ.");
            Items = _store.GetAll();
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
            Items = _store.GetAll();
            return Page();
        }

        return RedirectToPage();
    }
}
