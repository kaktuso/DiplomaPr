using Diploma1.Application.Events;
using Diploma1.Domain.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Diploma1.Infrastructure.Events;

/// <summary>
/// Реализация диспетчера доменных событий.
/// Разрешает обработчики через DI-контейнер.
/// </summary>
public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(IServiceProvider serviceProvider, ILogger<DomainEventDispatcher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var eventType = domainEvent.GetType();
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(eventType);

        var handlers = _serviceProvider.GetServices(handlerType);

        foreach (var handler in handlers)
        {
            if (handler is null) continue;

            try
            {
                var method = handlerType.GetMethod("HandleAsync");
                if (method is not null)
                {
                    var task = (Task?)method.Invoke(handler, [domainEvent, cancellationToken]);
                    if (task is not null)
                        await task;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Ошибка при обработке доменного события {EventType} обработчиком {HandlerType}",
                    eventType.Name, handler.GetType().Name);
            }
        }

        _logger.LogDebug("Доменное событие {EventType} обработано", eventType.Name);
    }

    /// <inheritdoc />
    public async Task DispatchAllAsync(IHasDomainEvents entity, CancellationToken cancellationToken = default)
    {
        var events = entity.DomainEvents.ToList();
        entity.ClearDomainEvents();

        foreach (var domainEvent in events)
        {
            await DispatchAsync(domainEvent, cancellationToken);
        }
    }
}
