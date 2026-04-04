using Diploma1.Application.Audit;
using Diploma1.Application.Events;
using Diploma1.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Diploma1.Infrastructure.Events.Handlers;

/// <summary>
/// Обработчик события создания сотрудника — записывает в аудит.
/// </summary>
public sealed class EmployeeCreatedAuditHandler : IDomainEventHandler<EmployeeCreatedEvent>
{
    private readonly IAuditService _auditService;
    private readonly ILogger<EmployeeCreatedAuditHandler> _logger;

    public EmployeeCreatedAuditHandler(IAuditService auditService, ILogger<EmployeeCreatedAuditHandler> logger)
    {
        _auditService = auditService;
        _logger = logger;
    }

    public Task HandleAsync(EmployeeCreatedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _auditService.Log(
            domainEvent.Email,
            domainEvent.FullName,
            AuditActionType.Create,
            AuditEntityCategory.Employee,
            domainEvent.EmployeeId,
            $"Создан сотрудник: {domainEvent.FullName} (роль: {domainEvent.Role})");

        _logger.LogInformation("Аудит: создан сотрудник {FullName} ({Email})", domainEvent.FullName, domainEvent.Email);

        return Task.CompletedTask;
    }
}

/// <summary>
/// Обработчик события изменения статуса аттестации — записывает в аудит.
/// </summary>
public sealed class AttestationStatusChangedAuditHandler : IDomainEventHandler<AttestationStatusChangedEvent>
{
    private readonly IAuditService _auditService;
    private readonly ILogger<AttestationStatusChangedAuditHandler> _logger;

    public AttestationStatusChangedAuditHandler(IAuditService auditService, ILogger<AttestationStatusChangedAuditHandler> logger)
    {
        _auditService = auditService;
        _logger = logger;
    }

    public Task HandleAsync(AttestationStatusChangedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _auditService.Log(new AuditEntry
        {
            Action = AuditActionType.Update,
            EntityCategory = AuditEntityCategory.Attestation,
            EntityId = domainEvent.AttestationId,
            Description = $"Статус аттестации изменён: {domainEvent.OldStatus} → {domainEvent.NewStatus}",
            OldValue = domainEvent.OldStatus.ToString(),
            NewValue = domainEvent.NewStatus.ToString(),
            UserEmail = "system",
            UserName = "Система"
        });

        _logger.LogInformation(
            "Аудит: аттестация {AttestationId} — статус {OldStatus} → {NewStatus}",
            domainEvent.AttestationId, domainEvent.OldStatus, domainEvent.NewStatus);

        return Task.CompletedTask;
    }
}

/// <summary>
/// Обработчик события завершения инструктажа — записывает в аудит.
/// </summary>
public sealed class BriefingCompletedAuditHandler : IDomainEventHandler<BriefingCompletedEvent>
{
    private readonly IAuditService _auditService;
    private readonly ILogger<BriefingCompletedAuditHandler> _logger;

    public BriefingCompletedAuditHandler(IAuditService auditService, ILogger<BriefingCompletedAuditHandler> logger)
    {
        _auditService = auditService;
        _logger = logger;
    }

    public Task HandleAsync(BriefingCompletedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _auditService.Log(new AuditEntry
        {
            Action = AuditActionType.Complete,
            EntityCategory = AuditEntityCategory.Briefing,
            EntityId = domainEvent.BriefingId,
            Description = $"Инструктаж «{domainEvent.Title}» завершён ({domainEvent.BriefingType}), " +
                          $"отдел: {domainEvent.Department}, выполнил: {domainEvent.CompletedBy}",
            UserEmail = domainEvent.CompletedBy,
            UserName = domainEvent.CompletedBy
        });

        _logger.LogInformation("Аудит: инструктаж {BriefingId} «{Title}» завершён", domainEvent.BriefingId, domainEvent.Title);

        return Task.CompletedTask;
    }
}

/// <summary>
/// Обработчик события обнаружения нарушений на рабочем месте — записывает в аудит.
/// </summary>
public sealed class WorkplaceViolationAuditHandler : IDomainEventHandler<WorkplaceViolationDetectedEvent>
{
    private readonly IAuditService _auditService;
    private readonly ILogger<WorkplaceViolationAuditHandler> _logger;

    public WorkplaceViolationAuditHandler(IAuditService auditService, ILogger<WorkplaceViolationAuditHandler> logger)
    {
        _auditService = auditService;
        _logger = logger;
    }

    public Task HandleAsync(WorkplaceViolationDetectedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        var violationList = string.Join("; ", domainEvent.Violations);

        _auditService.Log(new AuditEntry
        {
            Action = AuditActionType.Create,
            EntityCategory = AuditEntityCategory.Monitoring,
            EntityId = domainEvent.MonitoringRecordId,
            Description = $"Обнаружены нарушения на рабочем месте ({domainEvent.Violations.Count} шт.): {violationList}",
            NewValue = violationList,
            UserEmail = "system",
            UserName = "Система мониторинга"
        });

        _logger.LogWarning(
            "Нарушения на рабочем месте {WorkplaceId}: {Violations}",
            domainEvent.WorkplaceId, violationList);

        return Task.CompletedTask;
    }
}
