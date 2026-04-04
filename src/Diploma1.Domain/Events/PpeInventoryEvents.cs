namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: создана новая инвентаризация СИЗ.
/// </summary>
public sealed class PpeInventoryCreatedEvent : DomainEvent
{
    public Guid InventoryId { get; }
    public string InventoryType { get; }
    public string Department { get; }
    public Guid ResponsibleEmployeeId { get; }
    public DateTime InventoryDate { get; }

    public PpeInventoryCreatedEvent(
        Guid inventoryId,
        string inventoryType,
        string department,
        Guid responsibleEmployeeId,
        DateTime inventoryDate)
    {
        InventoryId = inventoryId;
        InventoryType = inventoryType;
        Department = department;
        ResponsibleEmployeeId = responsibleEmployeeId;
        InventoryDate = inventoryDate;
    }

    public override string ToString()
        => $"PpeInventoryCreated: Id={InventoryId}, Type={InventoryType}, Dept={Department}, " +
           $"Responsible={ResponsibleEmployeeId}, Date={InventoryDate:O}";
}

/// <summary>
/// Событие: инвентаризация СИЗ завершена.
/// </summary>
public sealed class PpeInventoryCompletedEvent : DomainEvent
{
    public Guid InventoryId { get; }
    public string Department { get; }
    public string CompletedBy { get; }
    public DateTime CompletedAt { get; }
    public int TotalItems { get; }
    public int DefectiveItems { get; }
    public string Conclusion { get; }

    public PpeInventoryCompletedEvent(
        Guid inventoryId,
        string department,
        string completedBy,
        DateTime completedAt,
        int totalItems,
        int defectiveItems,
        string conclusion)
    {
        InventoryId = inventoryId;
        Department = department;
        CompletedBy = completedBy;
        CompletedAt = completedAt;
        TotalItems = totalItems;
        DefectiveItems = defectiveItems;
        Conclusion = conclusion;
    }

    public override string ToString()
        => $"PpeInventoryCompleted: Id={InventoryId}, Dept={Department}, By={CompletedBy}, " +
           $"At={CompletedAt:O}, Total={TotalItems}, Defective={DefectiveItems}";
}

/// <summary>
/// Событие: прогресс инвентаризации обновлён (чек-лист, количество СИЗ).
/// </summary>
public sealed class PpeInventoryProgressUpdatedEvent : DomainEvent
{
    public Guid InventoryId { get; }
    public int TotalItems { get; }
    public int DefectiveItems { get; }
    public string Conclusion { get; }
    public int ChecklistCompletedCount { get; }
    public int ChecklistTotalCount { get; }

    public PpeInventoryProgressUpdatedEvent(
        Guid inventoryId,
        int totalItems,
        int defectiveItems,
        string conclusion,
        int checklistCompletedCount,
        int checklistTotalCount)
    {
        InventoryId = inventoryId;
        TotalItems = totalItems;
        DefectiveItems = defectiveItems;
        Conclusion = conclusion;
        ChecklistCompletedCount = checklistCompletedCount;
        ChecklistTotalCount = checklistTotalCount;
    }

    public override string ToString()
        => $"PpeInventoryProgressUpdated: Id={InventoryId}, Total={TotalItems}, Defective={DefectiveItems}, " +
           $"Checklist={ChecklistCompletedCount}/{ChecklistTotalCount}";
}

/// <summary>
/// Событие: инвентаризация СИЗ удалена.
/// </summary>
public sealed class PpeInventoryDeletedEvent : DomainEvent
{
    public Guid InventoryId { get; }
    public string Department { get; }
    public string DeletedByEmail { get; }

    public PpeInventoryDeletedEvent(
        Guid inventoryId,
        string department,
        string deletedByEmail)
    {
        InventoryId = inventoryId;
        Department = department;
        DeletedByEmail = deletedByEmail;
    }

    public override string ToString()
        => $"PpeInventoryDeleted: Id={InventoryId}, Dept={Department}, By={DeletedByEmail}";
}
