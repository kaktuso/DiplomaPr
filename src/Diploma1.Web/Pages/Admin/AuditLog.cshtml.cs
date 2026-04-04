using Diploma1.Application.Audit;
using Diploma1.Web.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diploma1.Web.Pages.Admin;

[Authorize(Policy = PolicyNames.CanViewAuditLog)]
public class AuditLogModel : PagedPageModel
{
    private readonly IAuditService _auditService;

    public AuditLogModel(IAuditService auditService)
    {
        _auditService = auditService;
    }

    public List<AuditEntry> Entries { get; set; } = new();
    public int TotalCount { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SearchUser { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? ActionFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CategoryFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? DateFrom { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? DateTo { get; set; }

    protected override int DefaultPageSize => 25;

    public void OnGet()
    {
        IEnumerable<AuditEntry> entries = _auditService.GetAll();

        // Фильтрация по пользователю
        if (!string.IsNullOrWhiteSpace(SearchUser))
        {
            entries = entries.Where(e =>
                e.UserEmail.Contains(SearchUser, StringComparison.OrdinalIgnoreCase) ||
                e.UserName.Contains(SearchUser, StringComparison.OrdinalIgnoreCase));
        }

        // Фильтрация по типу действия
        if (!string.IsNullOrWhiteSpace(ActionFilter) &&
            Enum.TryParse<AuditActionType>(ActionFilter, out var actionType))
        {
            entries = entries.Where(e => e.Action == actionType);
        }

        // Фильтрация по категории сущности
        if (!string.IsNullOrWhiteSpace(CategoryFilter) &&
            Enum.TryParse<AuditEntityCategory>(CategoryFilter, out var category))
        {
            entries = entries.Where(e => e.EntityCategory == category);
        }

        // Фильтрация по дате
        if (DateTime.TryParse(DateFrom, out var dateFrom))
        {
            entries = entries.Where(e => e.Timestamp >= dateFrom);
        }

        if (DateTime.TryParse(DateTo, out var dateTo))
        {
            entries = entries.Where(e => e.Timestamp <= dateTo.AddDays(1));
        }

        var ordered = entries.OrderByDescending(e => e.Timestamp).ToList();
        TotalCount = ordered.Count;
        Entries = ApplyPaging(ordered);
    }

    public static string GetActionBadgeClass(AuditActionType action) => action switch
    {
        AuditActionType.Create => "bg-success",
        AuditActionType.Update => "bg-primary",
        AuditActionType.Delete => "bg-danger",
        AuditActionType.Access => "bg-info",
        AuditActionType.Authentication => "bg-secondary",
        AuditActionType.Export => "bg-warning text-dark",
        AuditActionType.Assign => "bg-primary",
        AuditActionType.Complete => "bg-success",
        AuditActionType.Approve => "bg-success",
        _ => "bg-secondary"
    };

    public static string GetActionDisplayName(AuditActionType action) => action switch
    {
        AuditActionType.Create => "Создание",
        AuditActionType.Update => "Обновление",
        AuditActionType.Delete => "Удаление",
        AuditActionType.Access => "Просмотр",
        AuditActionType.Authentication => "Авторизация",
        AuditActionType.Export => "Экспорт",
        AuditActionType.Assign => "Назначение",
        AuditActionType.Complete => "Завершение",
        AuditActionType.Approve => "Подтверждение",
        _ => action.ToString()
    };

    public static string GetCategoryDisplayName(AuditEntityCategory category) => category switch
    {
        AuditEntityCategory.Employee => "Сотрудник",
        AuditEntityCategory.Attestation => "Аттестация",
        AuditEntityCategory.Briefing => "Инструктаж",
        AuditEntityCategory.MedicalCommission => "Медкомиссия",
        AuditEntityCategory.PpeInventory => "Инвентаризация СИЗ",
        AuditEntityCategory.Certificate => "Удостоверение",
        AuditEntityCategory.Document => "Документ",
        AuditEntityCategory.Question => "Вопрос",
        AuditEntityCategory.Monitoring => "Мониторинг",
        AuditEntityCategory.TestResult => "Результат теста",
        AuditEntityCategory.AccidentCounter => "Счётчик происшествий",
        _ => category.ToString()
    };
}
