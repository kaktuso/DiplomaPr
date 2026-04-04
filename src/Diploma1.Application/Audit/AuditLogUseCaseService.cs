using Diploma1.Application.Common;
using Diploma1.Application.Queries;

namespace Diploma1.Application.Audit;

/// <summary>
/// Фильтр для запроса журнала аудита.
/// </summary>
public sealed class AuditFilterQuery
{
    public string? UserEmail { get; set; }
    public AuditActionType? Action { get; set; }
    public AuditEntityCategory? EntityCategory { get; set; }
    public Guid? EntityId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? SearchText { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
    public bool SortDescending { get; set; } = true;

    public bool HasAnyFilter =>
        !string.IsNullOrWhiteSpace(UserEmail) ||
        Action.HasValue ||
        EntityCategory.HasValue ||
        EntityId.HasValue ||
        DateFrom.HasValue ||
        DateTo.HasValue ||
        !string.IsNullOrWhiteSpace(SearchText);
}

/// <summary>
/// Use case сервис для работы с журналом аудита.
/// Предоставляет бизнес-логику поиска и фильтрации аудита.
/// </summary>
public sealed class AuditLogUseCaseService
{
    private readonly IAuditService _auditService;

    public AuditLogUseCaseService(IAuditService auditService)
    {
        _auditService = auditService;
    }

    /// <summary>
    /// Возвращает постраничный список записей аудита с фильтрацией.
    /// </summary>
    public PagedResult<AuditEntry> GetFiltered(AuditFilterQuery filter)
    {
        IEnumerable<AuditEntry> query = _auditService.GetAll();

        if (!string.IsNullOrWhiteSpace(filter.UserEmail))
            query = query.Where(x => string.Equals(x.UserEmail, filter.UserEmail, StringComparison.OrdinalIgnoreCase));

        if (filter.Action.HasValue)
            query = query.Where(x => x.Action == filter.Action.Value);

        if (filter.EntityCategory.HasValue)
            query = query.Where(x => x.EntityCategory == filter.EntityCategory.Value);

        if (filter.EntityId.HasValue)
            query = query.Where(x => x.EntityId == filter.EntityId.Value);

        if (filter.DateFrom.HasValue)
            query = query.Where(x => x.Timestamp >= filter.DateFrom.Value);

        if (filter.DateTo.HasValue)
            query = query.Where(x => x.Timestamp <= filter.DateTo.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(x =>
                x.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.UserName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.UserEmail.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        query = filter.SortDescending
            ? query.OrderByDescending(x => x.Timestamp)
            : query.OrderBy(x => x.Timestamp);

        return PagedResult<AuditEntry>.FromCollection(query, filter.Page, filter.PageSize);
    }

    /// <summary>
    /// Возвращает историю действий для конкретной сущности.
    /// </summary>
    public IReadOnlyList<AuditEntry> GetEntityHistory(AuditEntityCategory category, Guid entityId)
    {
        return _auditService.GetByEntity(category, entityId)
            .OrderByDescending(x => x.Timestamp)
            .ToList();
    }

    /// <summary>
    /// Возвращает последние N действий пользователя.
    /// </summary>
    public IReadOnlyList<AuditEntry> GetRecentUserActions(string userEmail, int count = 20)
    {
        return _auditService.GetByUser(userEmail)
            .OrderByDescending(x => x.Timestamp)
            .Take(count)
            .ToList();
    }

    /// <summary>
    /// Возвращает статистику аудита за период.
    /// </summary>
    public AuditStatistics GetStatistics(DateTime from, DateTime to)
    {
        var entries = _auditService.GetByDateRange(from, to);

        return new AuditStatistics
        {
            TotalEntries = entries.Count,
            Period = $"{from:dd.MM.yyyy} — {to:dd.MM.yyyy}",
            ByAction = entries
                .GroupBy(x => x.Action)
                .ToDictionary(g => g.Key.ToString(), g => g.Count()),
            ByCategory = entries
                .GroupBy(x => x.EntityCategory)
                .ToDictionary(g => g.Key.ToString(), g => g.Count()),
            ByUser = entries
                .GroupBy(x => x.UserEmail)
                .ToDictionary(g => g.Key, g => g.Count()),
            MostActiveUser = entries
                .GroupBy(x => x.UserEmail)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault() ?? "-",
            MostFrequentAction = entries
                .GroupBy(x => x.Action)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key.ToString())
                .FirstOrDefault() ?? "-"
        };
    }
}

/// <summary>
/// Статистика журнала аудита.
/// </summary>
public sealed class AuditStatistics
{
    public int TotalEntries { get; set; }
    public string Period { get; set; } = string.Empty;
    public Dictionary<string, int> ByAction { get; set; } = new();
    public Dictionary<string, int> ByCategory { get; set; } = new();
    public Dictionary<string, int> ByUser { get; set; } = new();
    public string MostActiveUser { get; set; } = string.Empty;
    public string MostFrequentAction { get; set; } = string.Empty;
}
