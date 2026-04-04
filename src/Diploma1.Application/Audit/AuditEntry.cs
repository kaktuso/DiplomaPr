namespace Diploma1.Application.Audit;

/// <summary>
/// Тип действия аудита.
/// </summary>
public enum AuditActionType
{
    /// <summary>
    /// Создание записи.
    /// </summary>
    Create,

    /// <summary>
    /// Обновление записи.
    /// </summary>
    Update,

    /// <summary>
    /// Удаление записи.
    /// </summary>
    Delete,

    /// <summary>
    /// Просмотр / доступ к данным.
    /// </summary>
    Access,

    /// <summary>
    /// Авторизация / аутентификация.
    /// </summary>
    Authentication,

    /// <summary>
    /// Экспорт данных (отчёт).
    /// </summary>
    Export,

    /// <summary>
    /// Назначение (аттестации, инструктажа и т.п.).
    /// </summary>
    Assign,

    /// <summary>
    /// Завершение процесса.
    /// </summary>
    Complete,

    /// <summary>
    /// Подтверждение (справки, участия и т.п.).
    /// </summary>
    Approve
}

/// <summary>
/// Категория сущности в аудите.
/// </summary>
public enum AuditEntityCategory
{
    Employee,
    Attestation,
    Briefing,
    MedicalCommission,
    PpeInventory,
    Certificate,
    Document,
    Question,
    Monitoring,
    TestResult,
    AccidentCounter
}

/// <summary>
/// Запись журнала аудита.
/// </summary>
public sealed class AuditEntry
{
    /// <summary>
    /// Уникальный идентификатор записи.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Дата и время действия (UTC).
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Email пользователя, выполнившего действие.
    /// </summary>
    public string UserEmail { get; set; } = string.Empty;

    /// <summary>
    /// Имя пользователя (отображаемое).
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Тип действия.
    /// </summary>
    public AuditActionType Action { get; set; }

    /// <summary>
    /// Категория сущности.
    /// </summary>
    public AuditEntityCategory EntityCategory { get; set; }

    /// <summary>
    /// Идентификатор затронутой сущности (если применимо).
    /// </summary>
    public Guid? EntityId { get; set; }

    /// <summary>
    /// Описание действия (человекочитаемое).
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Предыдущее значение (JSON-сериализация, если применимо).
    /// </summary>
    public string? OldValue { get; set; }

    /// <summary>
    /// Новое значение (JSON-сериализация, если применимо).
    /// </summary>
    public string? NewValue { get; set; }

    /// <summary>
    /// IP-адрес пользователя (если доступен).
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User-Agent браузера (если доступен).
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Дополнительные метаданные.
    /// </summary>
    public string? Metadata { get; set; }

    public override string ToString()
        => $"[{Timestamp:O}] {UserEmail} — {Action} — {EntityCategory}" +
           (EntityId.HasValue ? $" ({EntityId})" : "") +
           $": {Description}";
}
