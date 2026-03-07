using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Diploma1.Infrastructure.Stores;

public class TestResultStoreService : ITestResultStoreService
{
    private readonly AppDbContext _context;
    private readonly IDataChangeNotifier _notifier;

    public TestResultStoreService(AppDbContext context, IDataChangeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public void Add(TestResultItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        item.Date = item.Date == default ? DateTime.UtcNow : item.Date;

        _context.TestResults.Add(new Diploma1.Domain.Entities.TestResult
        {
            Id = item.Id,
            EmployeeId = item.EmployeeId,
            UserName = item.UserName,
            Correct = item.Correct,
            Total = item.Total,
            Date = item.Date
        });
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
    }

    public IReadOnlyList<TestResultItem> GetAll() => _context.TestResults
        .AsNoTracking()
        .OrderByDescending(x => x.Date)
        .Select(x => new TestResultItem
        {
            Id = x.Id,
            EmployeeId = x.EmployeeId,
            UserName = x.UserName,
            Correct = x.Correct,
            Total = x.Total,
            Date = x.Date
        })
        .ToList();

    public TestResultItem? GetLatestForEmployee(Guid employeeId) => _context.TestResults
        .AsNoTracking()
        .Where(x => x.EmployeeId == employeeId)
        .OrderByDescending(x => x.Date)
        .Select(x => new TestResultItem
        {
            Id = x.Id,
            EmployeeId = x.EmployeeId,
            UserName = x.UserName,
            Correct = x.Correct,
            Total = x.Total,
            Date = x.Date
        })
        .FirstOrDefault();
}
