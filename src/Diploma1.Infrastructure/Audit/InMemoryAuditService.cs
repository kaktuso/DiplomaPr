using Diploma1.Application.Audit;

namespace Diploma1.Infrastructure.Audit;

/// <summary>
/// In-memory реализация сервиса аудита.
/// Хранит записи в потокобезопасной коллекции.
/// </summary>
public sealed class InMemoryAuditService : IAuditService
{
    private readonly object _lock = new();
    private readonly List<AuditEntry> _entries = new();

    /// <summary>
    /// Максимальное количество записей (для предотвращения утечки памяти).
    /// </summary>
    private const int MaxEntries = 10_000;

    /// <inheritdoc />
    public void Log(AuditEntry entry)
    {
        lock (_lock)
        {
            _entries.Add(entry);

            // Очистка самых старых записей при превышении лимита
            if (_entries.Count > MaxEntries)
            {
                var removeCount = _entries.Count - MaxEntries;
                _entries.RemoveRange(0, removeCount);
            }
        }
    }

    /// <inheritdoc />
    public void Log(
        string userEmail,
        string userName,
        AuditActionType action,
        AuditEntityCategory entityCategory,
        Guid? entityId,
        string description,
        string? oldValue = null,
        string? newValue = null)
    {
        var entry = new AuditEntry
        {
            Id = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            UserEmail = userEmail,
            UserName = userName,
            Action = action,
            EntityCategory = entityCategory,
            EntityId = entityId,
            Description = description,
            OldValue = oldValue,
            NewValue = newValue
        };

        Log(entry);
    }

    /// <inheritdoc />
    public IReadOnlyList<AuditEntry> GetAll()
    {
        lock (_lock)
        {
            return _entries.ToList();
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<AuditEntry> GetByEntity(AuditEntityCategory category, Guid entityId)
    {
        lock (_lock)
        {
            return _entries
                .Where(x => x.EntityCategory == category && x.EntityId == entityId)
                .OrderByDescending(x => x.Timestamp)
                .ToList();
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<AuditEntry> GetByUser(string userEmail)
    {
        lock (_lock)
        {
            return _entries
                .Where(x => string.Equals(x.UserEmail, userEmail, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Timestamp)
                .ToList();
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<AuditEntry> GetByDateRange(DateTime from, DateTime to)
    {
        lock (_lock)
        {
            return _entries
                .Where(x => x.Timestamp >= from && x.Timestamp <= to)
                .OrderByDescending(x => x.Timestamp)
                .ToList();
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<AuditEntry> GetByAction(AuditActionType action)
    {
        lock (_lock)
        {
            return _entries
                .Where(x => x.Action == action)
                .OrderByDescending(x => x.Timestamp)
                .ToList();
        }
    }

    /// <inheritdoc />
    public int GetTotalCount()
    {
        lock (_lock)
        {
            return _entries.Count;
        }
    }
}
