using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Diploma1.Infrastructure.Stores;

public class DocumentStoreService : IDocumentStoreService
{
    private readonly AppDbContext _context;
    private readonly IDataChangeNotifier _notifier;

    public DocumentStoreService(AppDbContext context, IDataChangeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public IReadOnlyList<RegulatoryDocumentItem> GetAll() => _context.RegulatoryDocuments
        .AsNoTracking()
        .OrderByDescending(x => x.UploadedAt)
        .Select(x => new RegulatoryDocumentItem
        {
            Id = x.Id,
            Title = x.Title,
            FileName = x.FileName,
            ContentType = x.ContentType,
            Content = x.Content,
            UploadedAt = x.UploadedAt
        })
        .ToList();

    public RegulatoryDocumentItem? Get(Guid id) => _context.RegulatoryDocuments
        .AsNoTracking()
        .Where(x => x.Id == id)
        .Select(x => new RegulatoryDocumentItem
        {
            Id = x.Id,
            Title = x.Title,
            FileName = x.FileName,
            ContentType = x.ContentType,
            Content = x.Content,
            UploadedAt = x.UploadedAt
        })
        .FirstOrDefault();

    public void Add(RegulatoryDocumentItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        item.UploadedAt = item.UploadedAt == default ? DateTime.UtcNow : item.UploadedAt;
        _context.RegulatoryDocuments.Add(new Diploma1.Domain.Entities.RegulatoryDocument
        {
            Id = item.Id,
            Title = item.Title,
            FileName = item.FileName,
            ContentType = item.ContentType,
            Content = item.Content,
            UploadedAt = item.UploadedAt
        });
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
    }

    public bool Delete(Guid id)
    {
        var e = _context.RegulatoryDocuments.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        _context.RegulatoryDocuments.Remove(e);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }
}
