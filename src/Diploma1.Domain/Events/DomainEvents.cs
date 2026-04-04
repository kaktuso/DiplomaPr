using Diploma1.Domain.Enums;

namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: создан новый сотрудник.
/// </summary>
public sealed class EmployeeCreatedEvent : DomainEventBase
{
    public Guid EmployeeId { get; }
    public string FullName { get; }
    public string Email { get; }
    public Role Role { get; }

    public EmployeeCreatedEvent(Guid employeeId, string fullName, string email, Role role)
    {
        EmployeeId = employeeId;
        FullName = fullName;
        Email = email;
        Role = role;
    }
}

/// <summary>
/// Событие: статус аттестации изменён.
/// </summary>
public sealed class AttestationStatusChangedEvent : DomainEventBase
{
    public Guid AttestationId { get; }
    public Guid EmployeeId { get; }
    public AttestationStatus OldStatus { get; }
    public AttestationStatus NewStatus { get; }

    public AttestationStatusChangedEvent(
        Guid attestationId,
        Guid employeeId,
        AttestationStatus oldStatus,
        AttestationStatus newStatus)
    {
        AttestationId = attestationId;
        EmployeeId = employeeId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}

/// <summary>
/// Событие: обнаружено нарушение условий на рабочем месте.
/// </summary>
public sealed class WorkplaceViolationDetectedEvent : DomainEventBase
{
    public Guid WorkplaceId { get; }
    public Guid MonitoringRecordId { get; }
    public IReadOnlyList<string> Violations { get; }

    public WorkplaceViolationDetectedEvent(
        Guid workplaceId,
        Guid monitoringRecordId,
        IReadOnlyList<string> violations)
    {
        WorkplaceId = workplaceId;
        MonitoringRecordId = monitoringRecordId;
        Violations = violations;
    }
}
