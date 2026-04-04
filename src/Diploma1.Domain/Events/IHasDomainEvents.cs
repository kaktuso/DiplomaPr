namespace Diploma1.Domain.Events;

/// <summary>
/// Интерфейс сущности, поддерживающей доменные события.
/// </summary>
public interface IHasDomainEvents
{
    /// <summary>
    /// Доменные события, произошедшие с сущностью.
    /// </summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    /// <summary>
    /// Очистить все накопленные события (обычно вызывается после публикации).
    /// </summary>
    void ClearDomainEvents();
}
