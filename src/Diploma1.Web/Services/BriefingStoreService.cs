namespace Diploma1.Web.Services;

public class BriefingStoreService
{
    private readonly List<BriefingItem> _items = new();

    public IReadOnlyList<BriefingItem> GetAll() => _items.OrderByDescending(x => x.Date).ToList();

    public void Add(BriefingItem item)
    {
        item.Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id;
        if (!item.Checklist.Any())
        {
            item.Checklist = new List<BriefingChecklistItem>
            {
                new() { Name = "Ознакомление с рисками на рабочем месте" },
                new() { Name = "Инструктаж по СИЗ и безопасным приемам" },
                new() { Name = "Пояснение действий при ЧС" },
                new() { Name = "Ответы на вопросы сотрудников" }
            };
        }
        _items.Add(item);
    }

    public bool Delete(Guid id)
    {
        var e = _items.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        _items.Remove(e);
        return true;
    }

    public bool Complete(Guid id, string? completedBy = null)
    {
        var e = _items.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        e.IsCompleted = true;
        e.CompletedAt = DateTime.Now;
        e.CompletedBy = completedBy;
        return true;
    }

    public bool UpdateChecklist(Guid id, IReadOnlyList<bool> states)
    {
        var e = _items.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;
        for (var i = 0; i < e.Checklist.Count && i < states.Count; i++)
        {
            e.Checklist[i].IsDone = states[i];
        }
        return true;
    }

    public bool ConfirmParticipation(Guid id, string userName, string email)
    {
        var e = _items.FirstOrDefault(x => x.Id == id);
        if (e is null) return false;

        if (e.Confirmations.Any(c => string.Equals(c.Email, email, StringComparison.OrdinalIgnoreCase)))
            return true;

        e.Confirmations.Add(new BriefingConfirmation
        {
            UserName = userName,
            Email = email,
            ConfirmedAt = DateTime.Now
        });
        return true;
    }
}

public class BriefingItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public string InstructorEmail { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
    public List<BriefingChecklistItem> Checklist { get; set; } = new();
    public List<BriefingConfirmation> Confirmations { get; set; } = new();
}

public class BriefingChecklistItem
{
    public string Name { get; set; } = string.Empty;
    public bool IsDone { get; set; }
}

public class BriefingConfirmation
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime ConfirmedAt { get; set; }
}
