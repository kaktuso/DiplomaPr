using Diploma1.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class DocumentsIndexModel : PageModel
{
    private readonly DocumentStoreService _store;
    public DocumentsIndexModel(DocumentStoreService store) => _store = store;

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

        if (Upload is null || Upload.Length == 0 || !string.Equals(Upload.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            Items = _store.GetAll();
            return Page();
        }

        await using var ms = new MemoryStream();
        await Upload.CopyToAsync(ms);

        _store.Add(new RegulatoryDocumentItem
        {
            Title = string.IsNullOrWhiteSpace(Title) ? Upload.FileName : Title,
            FileName = Upload.FileName,
            ContentType = Upload.ContentType,
            Content = ms.ToArray()
        });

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

        _store.Delete(id);
        return RedirectToPage();
    }
}
