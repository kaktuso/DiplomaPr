using Diploma1.Application.StoreModels;

namespace Diploma1.Application.Queries;

/// <summary>
/// Сервис применения фильтров к коллекции инструктажей (in-memory).
/// </summary>
public sealed class BriefingQueryFilterService
{
    /// <summary>
    /// Применяет фильтр к полному списку инструктажей и возвращает постраничный результат.
    /// </summary>
    public PagedResult<BriefingItem> Apply(IReadOnlyList<BriefingItem> source, BriefingFilterQuery filter)
    {
        IEnumerable<BriefingItem> query = source;

        if (!string.IsNullOrWhiteSpace(filter.BriefingType))
            query = query.Where(x => string.Equals(x.BriefingType, filter.BriefingType, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filter.Department))
            query = query.Where(x => string.Equals(x.Department, filter.Department, StringComparison.OrdinalIgnoreCase));

        if (filter.IsCompleted.HasValue)
            query = query.Where(x => x.IsCompleted == filter.IsCompleted.Value);

        if (filter.DateFrom.HasValue)
            query = query.Where(x => x.Date.Date >= filter.DateFrom.Value.Date);

        if (filter.DateTo.HasValue)
            query = query.Where(x => x.Date.Date <= filter.DateTo.Value.Date);

        if (!string.IsNullOrWhiteSpace(filter.InstructorEmail))
            query = query.Where(x => string.Equals(x.InstructorEmail, filter.InstructorEmail, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(x =>
                x.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.Instructor.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.Department.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        query = ApplySorting(query, filter.SortBy, filter.SortDescending);

        return PagedResult<BriefingItem>.FromCollection(query, filter.Page, filter.PageSize);
    }

    private static IEnumerable<BriefingItem> ApplySorting(IEnumerable<BriefingItem> query, string sortBy, bool desc)
    {
        return sortBy.ToLowerInvariant() switch
        {
            "title" => desc ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            "department" => desc ? query.OrderByDescending(x => x.Department) : query.OrderBy(x => x.Department),
            "instructor" => desc ? query.OrderByDescending(x => x.Instructor) : query.OrderBy(x => x.Instructor),
            "type" or "briefingtype" => desc ? query.OrderByDescending(x => x.BriefingType) : query.OrderBy(x => x.BriefingType),
            _ => desc ? query.OrderByDescending(x => x.Date) : query.OrderBy(x => x.Date)
        };
    }
}

/// <summary>
/// Сервис применения фильтров к коллекции медкомиссий (in-memory).
/// </summary>
public sealed class MedicalCommissionQueryFilterService
{
    public PagedResult<MedicalCommissionItem> Apply(IReadOnlyList<MedicalCommissionItem> source, MedicalCommissionFilterQuery filter)
    {
        IEnumerable<MedicalCommissionItem> query = source;

        if (!string.IsNullOrWhiteSpace(filter.CommissionType))
            query = query.Where(x => string.Equals(x.CommissionType, filter.CommissionType, StringComparison.OrdinalIgnoreCase));

        if (filter.EmployeeId.HasValue)
            query = query.Where(x => x.EmployeeId == filter.EmployeeId.Value);

        if (filter.DoctorId.HasValue)
            query = query.Where(x => x.DoctorId == filter.DoctorId.Value);

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(x => string.Equals(x.Status, filter.Status, StringComparison.OrdinalIgnoreCase));

        if (filter.DateFrom.HasValue)
            query = query.Where(x => x.CommissionDate.Date >= filter.DateFrom.Value.Date);

        if (filter.DateTo.HasValue)
            query = query.Where(x => x.CommissionDate.Date <= filter.DateTo.Value.Date);

        if (filter.HasViolations.HasValue)
            query = query.Where(x => x.HasViolations == filter.HasViolations.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(x =>
                x.EmployeeName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.DoctorName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.WorkplaceName.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        query = ApplySorting(query, filter.SortBy, filter.SortDescending);

        return PagedResult<MedicalCommissionItem>.FromCollection(query, filter.Page, filter.PageSize);
    }

    private static IEnumerable<MedicalCommissionItem> ApplySorting(IEnumerable<MedicalCommissionItem> query, string sortBy, bool desc)
    {
        return sortBy.ToLowerInvariant() switch
        {
            "employee" or "employeename" => desc ? query.OrderByDescending(x => x.EmployeeName) : query.OrderBy(x => x.EmployeeName),
            "doctor" or "doctorname" => desc ? query.OrderByDescending(x => x.DoctorName) : query.OrderBy(x => x.DoctorName),
            "type" or "commissiontype" => desc ? query.OrderByDescending(x => x.CommissionType) : query.OrderBy(x => x.CommissionType),
            "status" => desc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
            "nextduedate" => desc ? query.OrderByDescending(x => x.NextDueDate) : query.OrderBy(x => x.NextDueDate),
            _ => desc ? query.OrderByDescending(x => x.CommissionDate) : query.OrderBy(x => x.CommissionDate)
        };
    }
}

/// <summary>
/// Сервис применения фильтров к коллекции инвентаризаций СИЗ (in-memory).
/// </summary>
public sealed class PpeInventoryQueryFilterService
{
    public PagedResult<PpeInventoryItem> Apply(IReadOnlyList<PpeInventoryItem> source, PpeInventoryFilterQuery filter)
    {
        IEnumerable<PpeInventoryItem> query = source;

        if (!string.IsNullOrWhiteSpace(filter.InventoryType))
            query = query.Where(x => string.Equals(x.InventoryType, filter.InventoryType, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filter.Department))
            query = query.Where(x => string.Equals(x.Department, filter.Department, StringComparison.OrdinalIgnoreCase));

        if (filter.IsCompleted.HasValue)
            query = query.Where(x => x.IsCompleted == filter.IsCompleted.Value);

        if (filter.DateFrom.HasValue)
            query = query.Where(x => x.InventoryDate.Date >= filter.DateFrom.Value.Date);

        if (filter.DateTo.HasValue)
            query = query.Where(x => x.InventoryDate.Date <= filter.DateTo.Value.Date);

        if (filter.ResponsibleEmployeeId.HasValue)
            query = query.Where(x => x.ResponsibleEmployeeId == filter.ResponsibleEmployeeId.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(x =>
                x.Department.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.ResponsibleName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.Conclusion.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        query = ApplySorting(query, filter.SortBy, filter.SortDescending);

        return PagedResult<PpeInventoryItem>.FromCollection(query, filter.Page, filter.PageSize);
    }

    private static IEnumerable<PpeInventoryItem> ApplySorting(IEnumerable<PpeInventoryItem> query, string sortBy, bool desc)
    {
        return sortBy.ToLowerInvariant() switch
        {
            "department" => desc ? query.OrderByDescending(x => x.Department) : query.OrderBy(x => x.Department),
            "responsible" or "responsiblename" => desc ? query.OrderByDescending(x => x.ResponsibleName) : query.OrderBy(x => x.ResponsibleName),
            "type" or "inventorytype" => desc ? query.OrderByDescending(x => x.InventoryType) : query.OrderBy(x => x.InventoryType),
            "totalitems" => desc ? query.OrderByDescending(x => x.TotalItems) : query.OrderBy(x => x.TotalItems),
            _ => desc ? query.OrderByDescending(x => x.InventoryDate) : query.OrderBy(x => x.InventoryDate)
        };
    }
}

/// <summary>
/// Сервис применения фильтров к коллекции справок/сертификатов (in-memory).
/// </summary>
public sealed class CertificateQueryFilterService
{
    public PagedResult<CertificateItem> Apply(IReadOnlyList<CertificateItem> source, CertificateFilterQuery filter)
    {
        IEnumerable<CertificateItem> query = source;

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(x => string.Equals(x.Status, filter.Status, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filter.EmployeeEmail))
            query = query.Where(x => string.Equals(x.EmployeeEmail, filter.EmployeeEmail, StringComparison.OrdinalIgnoreCase));

        if (filter.ExpiryDateFrom.HasValue)
            query = query.Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value.Date >= filter.ExpiryDateFrom.Value.Date);

        if (filter.ExpiryDateTo.HasValue)
            query = query.Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value.Date <= filter.ExpiryDateTo.Value.Date);

        if (filter.OnlyExpiringSoon == true)
        {
            var threshold = DateTime.Today.AddDays(filter.ExpiringSoonDays);
            query = query.Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value.Date <= threshold && x.ExpiryDate.Value.Date >= DateTime.Today);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            var search = filter.SearchText.Trim();
            query = query.Where(x =>
                x.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.EmployeeUserName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.Comment.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        query = ApplySorting(query, filter.SortBy, filter.SortDescending);

        return PagedResult<CertificateItem>.FromCollection(query, filter.Page, filter.PageSize);
    }

    private static IEnumerable<CertificateItem> ApplySorting(IEnumerable<CertificateItem> query, string sortBy, bool desc)
    {
        return sortBy.ToLowerInvariant() switch
        {
            "title" => desc ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            "status" => desc ? query.OrderByDescending(x => x.Status) : query.OrderBy(x => x.Status),
            "employee" or "employeeusername" => desc ? query.OrderByDescending(x => x.EmployeeUserName) : query.OrderBy(x => x.EmployeeUserName),
            "expirydate" => desc ? query.OrderByDescending(x => x.ExpiryDate) : query.OrderBy(x => x.ExpiryDate),
            _ => desc ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt)
        };
    }
}
