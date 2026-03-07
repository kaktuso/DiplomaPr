using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;

namespace Diploma1.Infrastructure.Stores;

public class MedicalCommissionStoreService : IMedicalCommissionStoreService
{
    private readonly List<MedicalCommissionItem> _items = new();

    public IReadOnlyList<MedicalCommissionItem> GetAll() => _items.OrderByDescending(x => x.CreatedAt).ToList();

    public MedicalCommissionItem? GetById(Guid id) => _items.FirstOrDefault(x => x.Id == id);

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
        existing.Status = item.Status;
        existing.ConductedAt = item.ConductedAt;
        existing.Conclusion = item.Conclusion;
    }

    public bool Delete(Guid id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        _items.Remove(item);
        return true;
    }

    public bool Conduct(Guid id, DateTime conductedAt, string result, string? conclusion)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;

        item.ConductedAt = conductedAt;
        item.Result = result;
        item.Conclusion = conclusion ?? string.Empty;
        item.Status = "Проведена";
        item.NextDueDate = conductedAt.AddMonths(item.HasViolations ? 6 : 12);
        return true;
    }
}
