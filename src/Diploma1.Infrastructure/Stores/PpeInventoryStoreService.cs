using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Diploma1.Infrastructure.Stores;

public class PpeInventoryStoreService : IPpeInventoryStoreService
{
    private readonly AppDbContext _context;
    private readonly IDataChangeNotifier _notifier;

    public PpeInventoryStoreService(AppDbContext context, IDataChangeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public IReadOnlyList<PpeInventoryItem> GetAll() => _context.PpeInventories
        .AsNoTracking()
        .OrderByDescending(x => x.InventoryDate)
        .Select(x => new PpeInventoryItem
        {
            Id = x.Id,
            InventoryType = x.InventoryType,
            Department = x.Department,
            ResponsibleEmployeeId = x.ResponsibleEmployeeId,
            ResponsibleName = x.ResponsibleName,
            ResponsibleEmail = x.ResponsibleEmail,
            InventoryDate = x.InventoryDate,
            TotalItems = x.TotalItems,
            DefectiveItems = x.DefectiveItems,
            Conclusion = x.Conclusion,
            IsCompleted = x.IsCompleted,
            CompletedAt = x.CompletedAt,
            CompletedBy = x.CompletedBy,
            Checklist = DeserializeChecklist(x.ChecklistJson),
            Confirmations = DeserializeConfirmations(x.ConfirmationsJson)
        })
        .ToList();

    public void Add(PpeInventoryItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        if (!item.Checklist.Any())
        {
            item.Checklist = DefaultChecklist();
        }

        var responsibleId = item.ResponsibleEmployeeId;
        if (responsibleId == Guid.Empty)
        {
            responsibleId = _context.Employees
                .Where(e => e.Email.Value == item.ResponsibleEmail)
                .Select(e => e.Id)
                .FirstOrDefault();
        }

        if (responsibleId == Guid.Empty)
            return;

        _context.PpeInventories.Add(new Diploma1.Domain.Entities.PpeInventory
        {
            Id = item.Id,
            InventoryType = item.InventoryType,
            Department = item.Department,
            ResponsibleEmployeeId = responsibleId,
            ResponsibleName = item.ResponsibleName,
            ResponsibleEmail = item.ResponsibleEmail,
            InventoryDate = item.InventoryDate,
            TotalItems = item.TotalItems,
            DefectiveItems = item.DefectiveItems,
            Conclusion = item.Conclusion,
            IsCompleted = item.IsCompleted,
            CompletedAt = item.CompletedAt,
            CompletedBy = item.CompletedBy,
            ChecklistJson = JsonSerializer.Serialize(item.Checklist),
            ConfirmationsJson = JsonSerializer.Serialize(item.Confirmations),
            CreatedAt = DateTime.UtcNow
        });
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
    }

    public bool Delete(Guid id)
    {
        var item = _context.PpeInventories.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        _context.PpeInventories.Remove(item);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool Complete(Guid id, string? completedBy = null)
    {
        var item = _context.PpeInventories.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        item.IsCompleted = true;
        item.CompletedAt = DateTime.Now;
        item.CompletedBy = completedBy;
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool UpdateChecklist(Guid id, IReadOnlyList<bool> states)
    {
        var item = _context.PpeInventories.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        var checklist = DeserializeChecklist(item.ChecklistJson);
        if (!checklist.Any())
            checklist = DefaultChecklist();

        for (var i = 0; i < checklist.Count && i < states.Count; i++)
        {
            checklist[i].IsDone = states[i];
        }
        item.ChecklistJson = JsonSerializer.Serialize(checklist);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool UpdateExecutionData(Guid id, int totalItems, int defectiveItems, string conclusion)
    {
        var item = _context.PpeInventories.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;

        item.TotalItems = totalItems;
        item.DefectiveItems = defectiveItems;
        item.Conclusion = conclusion;
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool ConfirmParticipation(Guid id, string userName, string email)
    {
        var item = _context.PpeInventories.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;

        var confirmations = DeserializeConfirmations(item.ConfirmationsJson);

        if (confirmations.Any(c => string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)))
            return true;

        confirmations.Add(new PpeInventoryConfirmation
        {
            UserName = userName,
            Email = email,
            ConfirmedAt = DateTime.Now
        });

        item.ConfirmationsJson = JsonSerializer.Serialize(confirmations);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    private static List<PpeInventoryChecklistItem> DefaultChecklist() =>
        new()
        {
            new() { Name = "Проверка наличия СИЗ по нормам" },
            new() { Name = "Оценка состояния и срока годности" },
            new() { Name = "Фиксация дефектных СИЗ" },
            new() { Name = "Оформление заключения по результатам" }
        };

    private static List<PpeInventoryChecklistItem> DeserializeChecklist(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<PpeInventoryChecklistItem>();
        return JsonSerializer.Deserialize<List<PpeInventoryChecklistItem>>(json) ?? new List<PpeInventoryChecklistItem>();
    }

    private static List<PpeInventoryConfirmation> DeserializeConfirmations(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<PpeInventoryConfirmation>();
        return JsonSerializer.Deserialize<List<PpeInventoryConfirmation>>(json) ?? new List<PpeInventoryConfirmation>();
    }
}
