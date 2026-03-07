using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Diploma1.Infrastructure.Stores;

public class CertificateStoreService : ICertificateStoreService
{
    private readonly AppDbContext _context;
    private readonly IDataChangeNotifier _notifier;

    public CertificateStoreService(AppDbContext context, IDataChangeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public IReadOnlyList<CertificateItem> GetAll() => _context.Certificates
        .AsNoTracking()
        .OrderByDescending(x => x.CreatedAt)
        .Select(x => new CertificateItem
        {
            Id = x.Id,
            EmployeeUserName = x.EmployeeUserName,
            EmployeeEmail = x.EmployeeEmail,
            Title = x.Title,
            Comment = x.Comment,
            Status = x.Status,
            FileName = x.FileName,
            ContentType = x.ContentType,
            FileContent = x.FileContent,
            ExpiryDate = x.ExpiryDate,
            CreatedAt = x.CreatedAt
        })
        .ToList();

    public void Add(CertificateItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        item.CreatedAt = item.CreatedAt == default ? DateTime.UtcNow : item.CreatedAt;
        _context.Certificates.Add(new Diploma1.Domain.Entities.Certificate
        {
            Id = item.Id,
            EmployeeUserName = item.EmployeeUserName,
            EmployeeEmail = item.EmployeeEmail,
            Title = item.Title,
            Comment = item.Comment,
            Status = item.Status,
            FileName = item.FileName,
            ContentType = item.ContentType,
            FileContent = item.FileContent,
            ExpiryDate = item.ExpiryDate,
            CreatedAt = item.CreatedAt
        });
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
    }

    public bool SetStatus(Guid id, string status)
    {
        var e = _context.Certificates.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        e.Status = status;
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool Delete(Guid id)
    {
        var e = _context.Certificates.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;

        _context.Certificates.Remove(e);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }
}
