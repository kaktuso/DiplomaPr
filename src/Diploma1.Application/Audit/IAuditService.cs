namespace Diploma1.Application.Audit;

/// <summary>
/// Интерфейс сервиса аудита (Application layer).
/// Инфраструктурная реализация отвечает за хранение.
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Записывает событие аудита.
    /// </summary>
    void Log(AuditEntry entry);

    /// <summary>
    /// Записывает событие аудита (упрощённая сигнатура).
    /// </summary>
    void Log(
        string userEmail,
        string userName,
        AuditActionType action,
        AuditEntityCategory entityCategory,
        Guid? entityId,
        string description,
        string? oldValue = null,
        string? newValue = null);

    /// <summary>
    /// Возвращает все записи аудита (для просмотра администратором).
    /// </summary>
    IReadOnlyList<AuditEntry> GetAll();

    /// <summary>
    /// Возвращает записи аудита для указанной сущности.
    /// </summary>
    IReadOnlyList<AuditEntry> GetByEntity(AuditEntityCategory category, Guid entityId);

    /// <summary>
    /// Возвращает записи аудита для указанного пользователя.
    /// </summary>
    IReadOnlyList<AuditEntry> GetByUser(string userEmail);

    /// <summary>
    /// Возвращает записи аудита за указанный период.
    /// </summary>
    IReadOnlyList<AuditEntry> GetByDateRange(DateTime from, DateTime to);

    /// <summary>
    /// Возвращает записи аудита по типу действия.
    /// </summary>
    IReadOnlyList<AuditEntry> GetByAction(AuditActionType action);

    /// <summary>
    /// Возвращает общее количество записей аудита.
    /// </summary>
    int GetTotalCount();
}
