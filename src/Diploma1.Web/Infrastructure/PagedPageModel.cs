using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public abstract class PagedPageModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public int TotalPages { get; set; }

    protected virtual int DefaultPageSize => 10;

    protected List<T> ApplyPaging<T>(IEnumerable<T> source, int? pageSize = null)
    {
        var items = source.ToList();
        var size = Math.Max(1, pageSize ?? DefaultPageSize);

        TotalPages = Math.Max(1, (int)Math.Ceiling(items.Count / (double)size));
        PageNumber = Math.Clamp(PageNumber, 1, TotalPages);

        return items.Skip((PageNumber - 1) * size).Take(size).ToList();
    }
}
