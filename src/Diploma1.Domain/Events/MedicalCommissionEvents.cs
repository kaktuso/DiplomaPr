namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: медкомиссия назначена сотруднику.
/// </summary>
public sealed class MedicalCommissionAssignedEvent : DomainEvent
{
    public Guid CommissionId { get; }
    public Guid EmployeeId { get; }
    public Guid DoctorId { get; }
    public string CommissionType { get; }
    public DateTime CommissionDate { get; }
    public DateTime NextDueDate { get; }
    public bool HasViolations { get; }

    public MedicalCommissionAssignedEvent(
        Guid commissionId,
        Guid employeeId,
        Guid doctorId,
        string commissionType,
        DateTime commissionDate,
        DateTime nextDueDate,
        bool hasViolations)
    {
        CommissionId = commissionId;
        EmployeeId = employeeId;
        DoctorId = doctorId;
        CommissionType = commissionType;
        CommissionDate = commissionDate;
        NextDueDate = nextDueDate;
        HasViolations = hasViolations;
    }

    public override string ToString()
        => $"MedicalCommissionAssigned: Id={CommissionId}, Employee={EmployeeId}, Doctor={DoctorId}, " +
           $"Type={CommissionType}, Date={CommissionDate:O}, NextDue={NextDueDate:O}, HasViolations={HasViolations}";
}

/// <summary>
/// Событие: медкомиссия проведена (получен результат).
/// </summary>
public sealed class MedicalCommissionConductedEvent : DomainEvent
{
    public Guid CommissionId { get; }
    public Guid EmployeeId { get; }
    public DateTime ConductedAt { get; }
    public string Result { get; }
    public string? Conclusion { get; }

    public MedicalCommissionConductedEvent(
        Guid commissionId,
        Guid employeeId,
        DateTime conductedAt,
        string result,
        string? conclusion)
    {
        CommissionId = commissionId;
        EmployeeId = employeeId;
        ConductedAt = conductedAt;
        Result = result;
        Conclusion = conclusion;
    }

    public override string ToString()
        => $"MedicalCommissionConducted: Id={CommissionId}, Employee={EmployeeId}, " +
           $"At={ConductedAt:O}, Result={Result}, Conclusion={Conclusion}";
}

/// <summary>
/// Событие: медкомиссия удалена.
/// </summary>
public sealed class MedicalCommissionDeletedEvent : DomainEvent
{
    public Guid CommissionId { get; }
    public Guid EmployeeId { get; }
    public string DeletedByEmail { get; }

    public MedicalCommissionDeletedEvent(
        Guid commissionId,
        Guid employeeId,
        string deletedByEmail)
    {
        CommissionId = commissionId;
        EmployeeId = employeeId;
        DeletedByEmail = deletedByEmail;
    }

    public override string ToString()
        => $"MedicalCommissionDeleted: Id={CommissionId}, Employee={EmployeeId}, By={DeletedByEmail}";
}
