using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;

namespace Diploma1.Infrastructure.Stores;

public class CertificateStoreService : ICertificateStoreService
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
