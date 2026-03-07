using Diploma1.Domain.Interfaces;
using Diploma1.Application.Interfaces;
using Diploma1.Infrastructure.Persistence;

namespace Diploma1.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly IDataChangeNotifier _notifier;

        public UnitOfWork(AppDbContext context, IDataChangeNotifier notifier)
        {
            _context = context;
            _notifier = notifier;
        }
        public async Task<int> SaveChangesAsync()
        {
            var changes = await _context.SaveChangesAsync();
            if (changes > 0)
                await _notifier.NotifyDataChangedAsync();

            return changes;
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}