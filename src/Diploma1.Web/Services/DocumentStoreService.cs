namespace Diploma1.Web.Services;

public class DocumentStoreService
{
    private readonly List<RegulatoryDocumentItem> _items = new();

    public IReadOnlyList<RegulatoryDocumentItem> GetAll() => _items.OrderByDescending(x => x.UploadedAt).ToList();

    public RegulatoryDocumentItem? Get(Guid id) => _items.FirstOrDefault(x => x.Id == id);

    public void Add(RegulatoryDocumentItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        item.UploadedAt = item.UploadedAt == default ? DateTime.UtcNow : item.UploadedAt;
        _items.Add(item);
    }

    public bool Delete(Guid id)
    {
        var e = Get(id);
        if (e is null) return false;
        _items.Remove(e);
        return true;
    }
}

public class RegulatoryDocumentItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public DateTime UploadedAt { get; set; }
}
