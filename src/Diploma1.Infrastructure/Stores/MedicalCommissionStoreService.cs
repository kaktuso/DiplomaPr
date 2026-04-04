using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Diploma1.Infrastructure.Stores;

public class MedicalCommissionStoreService : IMedicalCommissionStoreService
{
    private readonly AppDbContext _context;
    private readonly IDataChangeNotifier _notifier;

    public MedicalCommissionStoreService(AppDbContext context, IDataChangeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;
    }

    public IReadOnlyList<MedicalCommissionItem> GetAll() => _context.MedicalCommissions
        .AsNoTracking()
        .OrderByDescending(x => x.CreatedAt)
        .Select(x => new MedicalCommissionItem
        {
            Id = x.Id,
            CommissionType = x.CommissionType,
            EmployeeId = x.EmployeeId,
            DoctorId = x.DoctorId,
            EmployeeName = x.EmployeeName,
            EmployeeEmail = x.EmployeeEmail,
            WorkplaceName = x.WorkplaceName,
            HasViolations = x.HasViolations,
            DoctorName = x.DoctorName,
            DoctorEmail = x.DoctorEmail,
            CommissionDate = x.CommissionDate,
            ConductedAt = x.ConductedAt,
            NextDueDate = x.NextDueDate,
            Result = x.Result,
            Status = x.Status,
            Conclusion = x.Conclusion,
            CreatedAt = x.CreatedAt
        })
        .ToList();

    public MedicalCommissionItem? GetById(Guid id) => _context.MedicalCommissions
        .AsNoTracking()
        .Where(x => x.Id == id)
        .Select(x => new MedicalCommissionItem
        {
            Id = x.Id,
            CommissionType = x.CommissionType,
            EmployeeId = x.EmployeeId,
            DoctorId = x.DoctorId,
            EmployeeName = x.EmployeeName,
            EmployeeEmail = x.EmployeeEmail,
            WorkplaceName = x.WorkplaceName,
            HasViolations = x.HasViolations,
            DoctorName = x.DoctorName,
            DoctorEmail = x.DoctorEmail,
            CommissionDate = x.CommissionDate,
            ConductedAt = x.ConductedAt,
            NextDueDate = x.NextDueDate,
            Result = x.Result,
            Status = x.Status,
            Conclusion = x.Conclusion,
            CreatedAt = x.CreatedAt
        })
        .FirstOrDefault();

    public void AddOrUpdate(MedicalCommissionItem item)
    {
        var employeeId = item.EmployeeId;
        var doctorId = item.DoctorId;

        if (employeeId == Guid.Empty || doctorId == Guid.Empty)
            return;

        if (item.Id == Guid.Empty)
            item.Id = Guid.NewGuid();
        item.CreatedAt = item.CreatedAt == default ? DateTime.UtcNow : item.CreatedAt;

        var existing = _context.MedicalCommissions.FirstOrDefault(x => x.Id == item.Id);
        if (existing is null)
        {
            _context.MedicalCommissions.Add(new Diploma1.Domain.Entities.MedicalCommission
            {
                Id = item.Id,
                CommissionType = item.CommissionType,
                EmployeeId = employeeId,
                EmployeeName = item.EmployeeName,
                EmployeeEmail = item.EmployeeEmail,
                WorkplaceName = item.WorkplaceName,
                HasViolations = item.HasViolations,
                DoctorId = doctorId,
                DoctorName = item.DoctorName,
                DoctorEmail = item.DoctorEmail,
                CommissionDate = item.CommissionDate,
                ConductedAt = item.ConductedAt,
                NextDueDate = item.NextDueDate,
                Result = item.Result,
                Status = item.Status,
                Conclusion = item.Conclusion,
                CreatedAt = item.CreatedAt
            });
            _context.SaveChanges();
            _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
            return;
        }

        existing.EmployeeId = employeeId;
        existing.CommissionType = item.CommissionType;
        existing.EmployeeName = item.EmployeeName;
        existing.EmployeeEmail = item.EmployeeEmail;
        existing.WorkplaceName = item.WorkplaceName;
        existing.HasViolations = item.HasViolations;
        existing.DoctorId = doctorId;
        existing.DoctorName = item.DoctorName;
        existing.DoctorEmail = item.DoctorEmail;
        existing.CommissionDate = item.CommissionDate;
        existing.NextDueDate = item.NextDueDate;
        existing.Result = item.Result;
        existing.Status = item.Status;
        existing.ConductedAt = item.ConductedAt;
        existing.Conclusion = item.Conclusion;
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
    }

    public bool Delete(Guid id)
    {
        var item = _context.MedicalCommissions.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;
        _context.MedicalCommissions.Remove(item);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool Conduct(Guid id, DateTime conductedAt, string result, string? conclusion)
    {
        var item = _context.MedicalCommissions.FirstOrDefault(x => x.Id == id);
        if (item is null) return false;

        item.ConductedAt = conductedAt;
        item.Result = result;
        item.Conclusion = conclusion ?? string.Empty;
        item.Status = "Проведена";
        item.NextDueDate = conductedAt.AddMonths(item.HasViolations ? 6 : 12);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }
}
