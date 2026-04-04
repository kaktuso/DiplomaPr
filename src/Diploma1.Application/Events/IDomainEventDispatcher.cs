using Diploma1.Domain.Events;

namespace Diploma1.Application.Events;

/// <summary>
/// Интерфейс обработчика доменного события.
/// </summary>
/// <typeparam name="TEvent">Тип события.</typeparam>
public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    /// <summary>
    /// Обрабатывает доменное событие.
    /// </summary>
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);
}

/// <summary>
/// Интерфейс диспетчера доменных событий.
/// </summary>
public interface IDomainEventDispatcher
{
    /// <summary>
    /// Публикует доменное событие всем зарегистрированным обработчикам.
    /// </summary>
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Публикует все доменные события из сущности и очищает их.
    /// </summary>
    Task DispatchAllAsync(IHasDomainEvents entity, CancellationToken cancellationToken = default);
}
