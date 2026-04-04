using Diploma1.Domain.Enums;

namespace Diploma1.Application.Queries;

/// <summary>
/// Фильтр для запроса списка аттестаций.
/// </summary>
public sealed class AttestationFilterQuery
{
    /// <summary>
    /// Фильтрация по статусу аттестации.
    /// </summary>
    public AttestationStatus? Status { get; set; }

    /// <summary>
    /// Фильтрация по идентификатору сотрудника.
    /// </summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>
    /// Фильтрация по идентификатору ответственного инженера.
    /// </summary>
    public Guid? ResponsibleEngineerId { get; set; }

    /// <summary>
    /// Начало диапазона дат.
    /// </summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>
    /// Конец диапазона дат.
    /// </summary>
    public DateTime? DateTo { get; set; }

    /// <summary>
    /// Поиск по ФИО сотрудника (подстрока).
    /// </summary>
    public string? SearchText { get; set; }

    /// <summary>
    /// Только просроченные аттестации (дата в прошлом, статус InProgress).
    /// </summary>
    public bool OnlyOverdue { get; set; }

    /// <summary>
    /// Номер страницы (1-based).
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// Размер страницы.
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Поле сортировки.
    /// </summary>
    public string SortBy { get; set; } = "Date";

    /// <summary>
    /// Направление сортировки (true = по убыванию).
    /// </summary>
    public bool SortDescending { get; set; } = true;

    /// <summary>
    /// Проверяет, установлен ли хотя бы один фильтр.
    /// </summary>
    public bool HasAnyFilter =>
        Status.HasValue ||
        EmployeeId.HasValue ||
        ResponsibleEngineerId.HasValue ||
        DateFrom.HasValue ||
        DateTo.HasValue ||
        !string.IsNullOrWhiteSpace(SearchText) ||
        OnlyOverdue;
}

/// <summary>
/// Фильтр для запроса списка инструктажей.
/// </summary>
public sealed class BriefingFilterQuery
{
    /// <summary>
    /// Тип инструктажа.
    /// </summary>
    public string? BriefingType { get; set; }

    /// <summary>
    /// Отдел.
    /// </summary>
    public string? Department { get; set; }

    /// <summary>
    /// Только завершённые.
    /// </summary>
    public bool? IsCompleted { get; set; }

    /// <summary>
    /// Начало диапазона дат.
    /// </summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>
    /// Конец диапазона дат.
    /// </summary>
    public DateTime? DateTo { get; set; }

    /// <summary>
    /// Поиск по теме или ответственному (подстрока).
    /// </summary>
    public string? SearchText { get; set; }

    /// <summary>
    /// Email ответственного (точное совпадение).
    /// </summary>
    public string? InstructorEmail { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "Date";
    public bool SortDescending { get; set; } = true;

    public bool HasAnyFilter =>
        !string.IsNullOrWhiteSpace(BriefingType) ||
        !string.IsNullOrWhiteSpace(Department) ||
        IsCompleted.HasValue ||
        DateFrom.HasValue ||
        DateTo.HasValue ||
        !string.IsNullOrWhiteSpace(SearchText) ||
        !string.IsNullOrWhiteSpace(InstructorEmail);
}

/// <summary>
/// Фильтр для запроса записей мониторинга условий труда.
/// </summary>
public sealed class MonitoringFilterQuery
{
    /// <summary>
    /// Идентификатор сотрудника.
    /// </summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>
    /// Только записи с нарушениями.
    /// </summary>
    public bool? OnlyViolations { get; set; }

    /// <summary>
    /// Начало диапазона дат.
    /// </summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>
    /// Конец диапазона дат.
    /// </summary>
    public DateTime? DateTo { get; set; }

    /// <summary>
    /// Фильтрация по диапазону температуры.
    /// </summary>
    public double? MinTemperature { get; set; }
    public double? MaxTemperature { get; set; }

    /// <summary>
    /// Поиск по описанию нарушения или вредным факторам.
    /// </summary>
    public string? SearchText { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "Date";
    public bool SortDescending { get; set; } = true;

    public bool HasAnyFilter =>
        EmployeeId.HasValue ||
        OnlyViolations.HasValue ||
        DateFrom.HasValue ||
        DateTo.HasValue ||
        MinTemperature.HasValue ||
        MaxTemperature.HasValue ||
        !string.IsNullOrWhiteSpace(SearchText);
}

/// <summary>
/// Фильтр для запроса медкомиссий.
/// </summary>
public sealed class MedicalCommissionFilterQuery
{
    public string? CommissionType { get; set; }
    public Guid? EmployeeId { get; set; }
    public Guid? DoctorId { get; set; }
    public string? Status { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public bool? HasViolations { get; set; }
    public string? SearchText { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "CommissionDate";
    public bool SortDescending { get; set; } = true;

    public bool HasAnyFilter =>
        !string.IsNullOrWhiteSpace(CommissionType) ||
        EmployeeId.HasValue ||
        DoctorId.HasValue ||
        !string.IsNullOrWhiteSpace(Status) ||
        DateFrom.HasValue ||
        DateTo.HasValue ||
        HasViolations.HasValue ||
        !string.IsNullOrWhiteSpace(SearchText);
}

/// <summary>
/// Фильтр для запроса инвентаризаций СИЗ.
/// </summary>
public sealed class PpeInventoryFilterQuery
{
    public string? InventoryType { get; set; }
    public string? Department { get; set; }
    public bool? IsCompleted { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public Guid? ResponsibleEmployeeId { get; set; }
    public string? SearchText { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "InventoryDate";
    public bool SortDescending { get; set; } = true;

    public bool HasAnyFilter =>
        !string.IsNullOrWhiteSpace(InventoryType) ||
        !string.IsNullOrWhiteSpace(Department) ||
        IsCompleted.HasValue ||
        DateFrom.HasValue ||
        DateTo.HasValue ||
        ResponsibleEmployeeId.HasValue ||
        !string.IsNullOrWhiteSpace(SearchText);
}

/// <summary>
/// Фильтр для запроса справок/сертификатов.
/// </summary>
public sealed class CertificateFilterQuery
{
    public string? Status { get; set; }
    public string? EmployeeEmail { get; set; }
    public DateTime? ExpiryDateFrom { get; set; }
    public DateTime? ExpiryDateTo { get; set; }
    public bool? OnlyExpiringSoon { get; set; }
    public string? SearchText { get; set; }

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;

    /// <summary>
    /// Количество дней для определения «истекающих скоро» справок.
    /// </summary>
    public int ExpiringSoonDays { get; set; } = 30;

    public bool HasAnyFilter =>
        !string.IsNullOrWhiteSpace(Status) ||
        !string.IsNullOrWhiteSpace(EmployeeEmail) ||
        ExpiryDateFrom.HasValue ||
        ExpiryDateTo.HasValue ||
        OnlyExpiringSoon.HasValue ||
        !string.IsNullOrWhiteSpace(SearchText);
}
