namespace Diploma1.Domain.Events;

/// <summary>
/// Маркерный интерфейс доменного события.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Время возникновения события (UTC).
    /// </summary>
    DateTime OccurredOn { get; }
}
