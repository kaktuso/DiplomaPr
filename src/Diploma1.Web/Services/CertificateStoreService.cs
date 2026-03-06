namespace Diploma1.Web.Services;

public class CertificateStoreService
{
    private readonly List<CertificateItem> _items = new();

    public IReadOnlyList<CertificateItem> GetAll() => _items.OrderByDescending(x => x.CreatedAt).ToList();

    public void Add(CertificateItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        item.CreatedAt = item.CreatedAt == default ? DateTime.UtcNow : item.CreatedAt;
        _items.Add(item);
    }

    public bool SetStatus(Guid id, string status)
    {
        var e = _items.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        e.Status = status;
        return true;
    }
}

public class CertificateItem
{
    public Guid Id { get; set; }
    public string EmployeeUserName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string Status { get; set; } = "Отправлено";
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
    public DateTime? ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
