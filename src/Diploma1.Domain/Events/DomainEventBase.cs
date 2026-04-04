namespace Diploma1.Domain.Events;

/// <summary>
/// Базовый класс доменного события с поддержкой IDomainEvent.
/// Наследует существующий DomainEvent для обратной совместимости.
/// </summary>
public abstract class DomainEventBase : DomainEvent, IDomainEvent
{
}
