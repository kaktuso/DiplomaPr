namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: инструктаж успешно завершён.
/// </summary>
public sealed class BriefingCompletedEvent : DomainEvent
{
    public Guid BriefingId { get; }
    public string Title { get; }
    public string Department { get; }
    public string BriefingType { get; }
    public string CompletedBy { get; }
    public DateTime CompletedAt { get; }

    public BriefingCompletedEvent(
        Guid briefingId,
        string title,
        string department,
        string briefingType,
        string completedBy,
        DateTime completedAt)
    {
        BriefingId = briefingId;
        Title = title;
        Department = department;
        BriefingType = briefingType;
        CompletedBy = completedBy;
        CompletedAt = completedAt;
    }

    public override string ToString()
        => $"BriefingCompleted: Id={BriefingId}, Title={Title}, Type={BriefingType}, By={CompletedBy}, At={CompletedAt:O}";
}

/// <summary>
/// Событие: инструктаж назначен.
/// </summary>
public sealed class BriefingAssignedEvent : DomainEvent
{
    public Guid BriefingId { get; }
    public string Title { get; }
    public string BriefingType { get; }
    public string Department { get; }
    public DateTime ScheduledDate { get; }
    public string InstructorName { get; }

    public BriefingAssignedEvent(
        Guid briefingId,
        string title,
        string briefingType,
        string department,
        DateTime scheduledDate,
        string instructorName)
    {
        BriefingId = briefingId;
        Title = title;
        BriefingType = briefingType;
        Department = department;
        ScheduledDate = scheduledDate;
        InstructorName = instructorName;
    }

    public override string ToString()
        => $"BriefingAssigned: Id={BriefingId}, Title={Title}, Type={BriefingType}, Dept={Department}, Date={ScheduledDate:O}";
}
