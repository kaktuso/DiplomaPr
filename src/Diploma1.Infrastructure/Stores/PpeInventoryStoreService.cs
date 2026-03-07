using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;

namespace Diploma1.Infrastructure.Stores;

public class PpeInventoryStoreService : IPpeInventoryStoreService
{
    private readonly List<PpeInventoryItem> _items = new();

    public IReadOnlyList<PpeInventoryItem> GetAll() => _items.OrderByDescending(x => x.InventoryDate).ToList();

    public void Add(PpeInventoryItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        if (!item.Checklist.Any())
        {
            item.Checklist = new List<PpeInventoryChecklistItem>
            {
                new() { Name = "Проверка наличия СИЗ по нормам" },
                new() { Name = "Оценка состояния и срока годности" },
                new() { Name = "Фиксация дефектных СИЗ" },
                new() { Name = "Оформление заключения по результатам" }
            };
        }
        _items.Add(item);
    }

    public bool Delete(Guid id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        _items.Remove(item);
        return true;
    }

    public bool Complete(Guid id, string? completedBy = null)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        item.IsCompleted = true;
        item.CompletedAt = DateTime.Now;
        item.CompletedBy = completedBy;
        return true;
    }

    public bool UpdateChecklist(Guid id, IReadOnlyList<bool> states)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        for (var i = 0; i < item.Checklist.Count && i < states.Count; i++)
        {
            item.Checklist[i].IsDone = states[i];
        }
        return true;
    }

    public bool UpdateExecutionData(Guid id, int totalItems, int defectiveItems, string conclusion)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;

        item.TotalItems = totalItems;
        item.DefectiveItems = defectiveItems;
        item.Conclusion = conclusion;
        return true;
    }

    public bool ConfirmParticipation(Guid id, string userName, string email)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;

        if (item.Confirmations.Any(c => string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)))
            return true;

        item.Confirmations.Add(new PpeInventoryConfirmation
        {
            UserName = userName,
            Email = email,
            ConfirmedAt = DateTime.Now
        });
        return true;
    }
}
