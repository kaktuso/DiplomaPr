namespace Diploma1.Domain.Entities;

public class PpeInventory
{
    public Guid Id { get; set; }
    public string InventoryType { get; set; } = "Плановая";
    public string Department { get; set; } = string.Empty;
    public Guid ResponsibleEmployeeId { get; set; }
    public Employee? ResponsibleEmployee { get; set; }
    public string ResponsibleName { get; set; } = string.Empty;
    public string ResponsibleEmail { get; set; } = string.Empty;
    public DateTime InventoryDate { get; set; }
    public int TotalItems { get; set; }
    public int DefectiveItems { get; set; }
    public string Conclusion { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
    public string ChecklistJson { get; set; } = "[]";
    public string ConfirmationsJson { get; set; } = "[]";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
