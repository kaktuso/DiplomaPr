namespace Diploma1.Domain.Entities;

public class MedicalCommission
{
    public Guid Id { get; set; }
    public string CommissionType { get; set; } = "Периодическая";
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string WorkplaceName { get; set; } = string.Empty;
    public Guid DoctorId { get; set; }
    public Employee? Doctor { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorEmail { get; set; } = string.Empty;
    public DateTime CommissionDate { get; set; }
    public DateTime? ConductedAt { get; set; }
    public DateTime NextDueDate { get; set; }
    public bool HasViolations { get; set; }
    public string Status { get; set; } = "Назначена";
    public string Result { get; set; } = string.Empty;
    public string Conclusion { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
