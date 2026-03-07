using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;

namespace Diploma1.Infrastructure.Stores;

public class DocumentStoreService : IDocumentStoreService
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
