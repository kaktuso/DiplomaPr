using Diploma1.Domain.Entities;
using Diploma1.Domain.Enums;

namespace Diploma1.Domain.Specifications;

/// <summary>
/// Спецификация: сотрудник имеет указанную роль.
/// </summary>
public sealed class EmployeeHasRoleSpecification : Specification<Employee>
{
    private readonly Role _role;

    public EmployeeHasRoleSpecification(Role role)
    {
        _role = role;
    }

    public override bool IsSatisfiedBy(Employee entity)
        => entity.Role == _role;
}

/// <summary>
/// Спецификация: сотрудник принадлежит указанному отделу.
/// </summary>
public sealed class EmployeeInDepartmentSpecification : Specification<Employee>
{
    private readonly Guid _departmentId;

    public EmployeeInDepartmentSpecification(Guid departmentId)
    {
        _departmentId = departmentId;
    }

    public override bool IsSatisfiedBy(Employee entity)
        => entity.DepartmentId == _departmentId;
}

/// <summary>
/// Спецификация: сотрудник работает на указанном рабочем месте.
/// </summary>
public sealed class EmployeeAtWorkplaceSpecification : Specification<Employee>
{
    private readonly Guid _workplaceId;

    public EmployeeAtWorkplaceSpecification(Guid workplaceId)
    {
        _workplaceId = workplaceId;
    }

    public override bool IsSatisfiedBy(Employee entity)
        => entity.WorkplaceId == _workplaceId;
}

/// <summary>
/// Спецификация: сотрудник с указанным email.
/// </summary>
public sealed class EmployeeWithEmailSpecification : Specification<Employee>
{
    private readonly string _email;

    public EmployeeWithEmailSpecification(string email)
    {
        _email = email;
    }

    public override bool IsSatisfiedBy(Employee entity)
        => string.Equals(entity.Email.Value, _email, StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Спецификация: сотрудник является инженером по ОТ или администратором.
/// </summary>
public sealed class EmployeeIsEngineerOrAdminSpecification : Specification<Employee>
{
    public override bool IsSatisfiedBy(Employee entity)
        => entity.Role is Role.SafetyEngineer or Role.Administrator;
}

/// <summary>
/// Спецификация: сотрудник является врачом.
/// </summary>
public sealed class EmployeeIsDoctorSpecification : Specification<Employee>
{
    public override bool IsSatisfiedBy(Employee entity)
        => entity.Role == Role.Doctor;
}

/// <summary>
/// Спецификация: ФИО сотрудника содержит указанный текст (поиск).
/// </summary>
public sealed class EmployeeNameContainsSpecification : Specification<Employee>
{
    private readonly string _searchText;

    public EmployeeNameContainsSpecification(string searchText)
    {
        _searchText = searchText?.Trim() ?? string.Empty;
    }

    public override bool IsSatisfiedBy(Employee entity)
    {
        if (string.IsNullOrEmpty(_searchText))
            return true;

        var fullName = $"{entity.FullName.FirstName} {entity.FullName.LastName}";
        return fullName.Contains(_searchText, StringComparison.OrdinalIgnoreCase);
    }
}
