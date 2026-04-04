namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: аттестация успешно пройдена сотрудником.
/// </summary>
public sealed class AttestationPassedEvent : DomainEvent
{
    public Guid AttestationId { get; }
    public Guid EmployeeId { get; }
    public int ScorePercent { get; }
    public DateTime PassedAt { get; }

    public AttestationPassedEvent(Guid attestationId, Guid employeeId, int scorePercent, DateTime passedAt)
    {
        AttestationId = attestationId;
        EmployeeId = employeeId;
        ScorePercent = scorePercent;
        PassedAt = passedAt;
    }

    public override string ToString()
        => $"AttestationPassed: Attestation={AttestationId}, Employee={EmployeeId}, Score={ScorePercent}%, At={PassedAt:O}";
}

/// <summary>
/// Событие: аттестация не пройдена (сотрудник не набрал проходной балл).
/// </summary>
public sealed class AttestationFailedEvent : DomainEvent
{
    public Guid AttestationId { get; }
    public Guid EmployeeId { get; }
    public int ScorePercent { get; }
    public DateTime? NextAttemptDate { get; }

    public AttestationFailedEvent(Guid attestationId, Guid employeeId, int scorePercent, DateTime? nextAttemptDate)
    {
        AttestationId = attestationId;
        EmployeeId = employeeId;
        ScorePercent = scorePercent;
        NextAttemptDate = nextAttemptDate;
    }

    public override string ToString()
        => $"AttestationFailed: Attestation={AttestationId}, Employee={EmployeeId}, Score={ScorePercent}%, NextAttempt={NextAttemptDate:O}";
}

/// <summary>
/// Событие: аттестация назначена группе сотрудников.
/// </summary>
public sealed class AttestationAssignedEvent : DomainEvent
{
    public IReadOnlyList<Guid> EmployeeIds { get; }
    public Guid? ResponsibleEngineerId { get; }
    public DateTime ScheduledDate { get; }

    public AttestationAssignedEvent(IReadOnlyList<Guid> employeeIds, Guid? responsibleEngineerId, DateTime scheduledDate)
    {
        EmployeeIds = employeeIds;
        ResponsibleEngineerId = responsibleEngineerId;
        ScheduledDate = scheduledDate;
    }

    public override string ToString()
        => $"AttestationAssigned: Employees={EmployeeIds.Count}, Engineer={ResponsibleEngineerId}, Date={ScheduledDate:O}";
}
