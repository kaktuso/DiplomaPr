using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Diploma1.Infrastructure.Stores;

public class BriefingStoreService : IBriefingStoreService
{
    private readonly AppDbContext _context;
    private readonly IDataChangeNotifier _notifier;

    public BriefingStoreService(AppDbContext context, IDataChangeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public IReadOnlyList<BriefingItem> GetAll() => _context.Briefings
        .AsNoTracking()
        .OrderByDescending(x => x.Date)
        .Select(x => new BriefingItem
        {
            Id = x.Id,
            Title = x.Title,
            BriefingType = x.BriefingType,
            Department = x.Department,
            Date = x.Date,
            Instructor = x.Instructor,
            InstructorEmail = x.InstructorEmail,
            IsCompleted = x.IsCompleted,
            CompletedAt = x.CompletedAt,
            CompletedBy = x.CompletedBy,
            Checklist = DeserializeChecklist(x.ChecklistJson),
            Confirmations = DeserializeConfirmations(x.ConfirmationsJson)
        })
        .ToList();

    public void Add(BriefingItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        if (!item.Checklist.Any())
        {
            item.Checklist = DefaultChecklist();
        }
        _context.Briefings.Add(new Diploma1.Domain.Entities.Briefing
        {
            Id = item.Id,
            Title = item.Title,
            BriefingType = item.BriefingType,
            Department = item.Department,
            Date = item.Date,
            Instructor = item.Instructor,
            InstructorEmail = item.InstructorEmail,
            IsCompleted = item.IsCompleted,
            CompletedAt = item.CompletedAt,
            CompletedBy = item.CompletedBy,
            ChecklistJson = JsonSerializer.Serialize(item.Checklist),
            ConfirmationsJson = JsonSerializer.Serialize(item.Confirmations)
        });
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
    }

    public bool Delete(Guid id)
    {
        var e = _context.Briefings.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        _context.Briefings.Remove(e);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool Complete(Guid id, string? completedBy = null)
    {
        var e = _context.Briefings.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        e.IsCompleted = true;
        e.CompletedAt = DateTime.Now;
        e.CompletedBy = completedBy;
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool UpdateChecklist(Guid id, IReadOnlyList<bool> states)
    {
        var e = _context.Briefings.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        var checklist = DeserializeChecklist(e.ChecklistJson);
        if (!checklist.Any())
            checklist = DefaultChecklist();

        for (var i = 0; i < checklist.Count && i < states.Count; i++)
        {
            checklist[i].IsDone = states[i];
        }
        e.ChecklistJson = JsonSerializer.Serialize(checklist);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool ConfirmParticipation(Guid id, string userName, string email)
    {
        var e = _context.Briefings.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;

        var confirmations = DeserializeConfirmations(e.ConfirmationsJson);

        if (confirmations.Any(c => string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)))
            return true;

        confirmations.Add(new BriefingConfirmation
        {
            UserName = userName,
            Email = email,
            ConfirmedAt = DateTime.Now
        });

        e.ConfirmationsJson = JsonSerializer.Serialize(confirmations);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    private static List<BriefingChecklistItem> DefaultChecklist() =>
        new()
        {
            new() { Name = "Ознакомление с рисками на рабочем месте" },
            new() { Name = "Инструктаж по СИЗ и безопасным приемам" },
            new() { Name = "Пояснение действий при ЧС" },
            new() { Name = "Ответы на вопросы сотрудников" }
        };

    private static List<BriefingChecklistItem> DeserializeChecklist(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<BriefingChecklistItem>();
        return JsonSerializer.Deserialize<List<BriefingChecklistItem>>(json) ?? new List<BriefingChecklistItem>();
    }

    private static List<BriefingConfirmation> DeserializeConfirmations(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<BriefingConfirmation>();
        return JsonSerializer.Deserialize<List<BriefingConfirmation>>(json) ?? new List<BriefingConfirmation>();
    }
}
