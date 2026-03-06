namespace Diploma1.Web.Services;

public class MedicalCommissionStoreService
{
    private readonly List<MedicalCommissionItem> _items = new();

    public IReadOnlyList<MedicalCommissionItem> GetAll() => _items.OrderByDescending(x => x.CreatedAt).ToList();

    public void AddOrUpdate(MedicalCommissionItem item)
    {
        if (item.Id == Guid.Empty) item.Id = Guid.NewGuid();
        item.CreatedAt = item.CreatedAt == default ? DateTime.UtcNow : item.CreatedAt;

        var existing = _items.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null)
        {
            _items.Add(item);
            return;
        }

        existing.EmployeeId = item.EmployeeId;
        existing.EmployeeName = item.EmployeeName;
        existing.EmployeeEmail = item.EmployeeEmail;
        existing.WorkplaceName = item.WorkplaceName;
        existing.HasViolations = item.HasViolations;
        existing.DoctorName = item.DoctorName;
        existing.DoctorEmail = item.DoctorEmail;
        existing.CommissionDate = item.CommissionDate;
        existing.NextDueDate = item.NextDueDate;
        existing.Result = item.Result;
    }
}

public class MedicalCommissionItem
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string WorkplaceName { get; set; } = string.Empty;
    public bool HasViolations { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorEmail { get; set; } = string.Empty;
    public DateTime CommissionDate { get; set; }
    public DateTime NextDueDate { get; set; }
    public string Result { get; set; } = "Назначена";
    public DateTime CreatedAt { get; set; }
}
