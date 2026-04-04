namespace Diploma1.Application.StoreModels;

public class BriefingItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BriefingType { get; set; } = "Вводный";
    public string Department { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public string InstructorEmail { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
    public List<BriefingChecklistItem> Checklist { get; set; } = new();
    public List<BriefingConfirmation> Confirmations { get; set; } = new();
}

public class BriefingChecklistItem
{
    public string Name { get; set; } = string.Empty;
    public bool IsDone { get; set; }
}

public class BriefingConfirmation
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime ConfirmedAt { get; set; }
}

public class CertificateItem
{
    public Guid Id { get; set; }
    public string EmployeeUserName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string Status { get; set; } = "Отправлено";
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
    public DateTime? ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RegulatoryDocumentItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/pdf";
    public byte[] Content { get; set; } = Array.Empty<byte>();
    public DateTime UploadedAt { get; set; }
}

public class TestResultItem
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Correct { get; set; }
    public int Total { get; set; }
    public int ScorePercent => Total == 0 ? 0 : (int)Math.Round((double)Correct * 100 / Total);
    public bool Passed => ScorePercent >= 70;
    public DateTime Date { get; set; }
}

public class MedicalCommissionItem
{
    public Guid Id { get; set; }
    public string CommissionType { get; set; } = "Периодическая";
    public Guid EmployeeId { get; set; }
    public Guid DoctorId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string WorkplaceName { get; set; } = string.Empty;
    public bool HasViolations { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorEmail { get; set; } = string.Empty;
    public DateTime CommissionDate { get; set; }
    public DateTime? ConductedAt { get; set; }
    public DateTime NextDueDate { get; set; }
    public string Result { get; set; } = "Назначена";
    public string Status { get; set; } = "Назначена";
    public string Conclusion { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class PpeInventoryItem
{
    public Guid Id { get; set; }
    public string InventoryType { get; set; } = "Плановая";
    public string Department { get; set; } = string.Empty;
    public Guid ResponsibleEmployeeId { get; set; }
    public string ResponsibleName { get; set; } = string.Empty;
    public string ResponsibleEmail { get; set; } = string.Empty;
    public DateTime InventoryDate { get; set; }
    public string Conclusion { get; set; } = string.Empty;
    public int TotalItems { get; set; }
    public int DefectiveItems { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
    public List<PpeInventoryChecklistItem> Checklist { get; set; } = new();
    public List<PpeInventoryConfirmation> Confirmations { get; set; } = new();
}

public class PpeInventoryChecklistItem
{
    public string Name { get; set; } = string.Empty;
    public bool IsDone { get; set; }
}

public class PpeInventoryConfirmation
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime ConfirmedAt { get; set; }
}
