using Diploma1.Domain.Entities;
using Diploma1.Domain.Enums;
using Diploma1.Domain.Specifications;
using Diploma1.Domain.ValueObjects;

namespace Diploma1.UnitTests.Domain.Specifications;

/// <summary>
/// Тесты для спецификаций Employee.
/// </summary>
public class EmployeeSpecificationsTests
{
    private static Employee CreateEmployee(
        Role role = Role.Employee,
        Guid? departmentId = null,
        Guid? workplaceId = null,
        string email = "test@example.com",
        string firstName = "Иван",
        string lastName = "Иванов")
    {
        return new Employee
        {
            Id = Guid.NewGuid(),
            FullName = new FullName(firstName, lastName),
            Email = Email.Create(email),
            Role = role,
            DepartmentId = departmentId ?? Guid.NewGuid(),
            WorkplaceId = workplaceId ?? Guid.NewGuid()
        };
    }

    [Fact]
    public void EmployeeHasRole_MatchingRole_ShouldReturnTrue()
    {
        var employee = CreateEmployee(Role.SafetyEngineer);
        var spec = new EmployeeHasRoleSpecification(Role.SafetyEngineer);

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeHasRole_DifferentRole_ShouldReturnFalse()
    {
        var employee = CreateEmployee(Role.Employee);
        var spec = new EmployeeHasRoleSpecification(Role.Administrator);

        Assert.False(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeInDepartment_MatchingDepartment_ShouldReturnTrue()
    {
        var deptId = Guid.NewGuid();
        var employee = CreateEmployee(departmentId: deptId);
        var spec = new EmployeeInDepartmentSpecification(deptId);

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeInDepartment_DifferentDepartment_ShouldReturnFalse()
    {
        var employee = CreateEmployee(departmentId: Guid.NewGuid());
        var spec = new EmployeeInDepartmentSpecification(Guid.NewGuid());

        Assert.False(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeAtWorkplace_MatchingWorkplace_ShouldReturnTrue()
    {
        var wpId = Guid.NewGuid();
        var employee = CreateEmployee(workplaceId: wpId);
        var spec = new EmployeeAtWorkplaceSpecification(wpId);

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeWithEmail_MatchingEmail_ShouldReturnTrue()
    {
        var employee = CreateEmployee(email: "user@example.com");
        var spec = new EmployeeWithEmailSpecification("user@example.com");

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeWithEmail_CaseInsensitive_ShouldReturnTrue()
    {
        var employee = CreateEmployee(email: "User@Example.COM");
        var spec = new EmployeeWithEmailSpecification("user@example.com");

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeWithEmail_DifferentEmail_ShouldReturnFalse()
    {
        var employee = CreateEmployee(email: "user@example.com");
        var spec = new EmployeeWithEmailSpecification("other@example.com");

        Assert.False(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeIsEngineerOrAdmin_SafetyEngineer_ShouldReturnTrue()
    {
        var employee = CreateEmployee(Role.SafetyEngineer);
        var spec = new EmployeeIsEngineerOrAdminSpecification();

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeIsEngineerOrAdmin_Administrator_ShouldReturnTrue()
    {
        var employee = CreateEmployee(Role.Administrator);
        var spec = new EmployeeIsEngineerOrAdminSpecification();

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeIsEngineerOrAdmin_RegularEmployee_ShouldReturnFalse()
    {
        var employee = CreateEmployee(Role.Employee);
        var spec = new EmployeeIsEngineerOrAdminSpecification();

        Assert.False(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeIsDoctorSpecification_Doctor_ShouldReturnTrue()
    {
        var employee = CreateEmployee(Role.Doctor);
        var spec = new EmployeeIsDoctorSpecification();

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeIsDoctorSpecification_NotDoctor_ShouldReturnFalse()
    {
        var employee = CreateEmployee(Role.Employee);
        var spec = new EmployeeIsDoctorSpecification();

        Assert.False(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeNameContains_MatchingText_ShouldReturnTrue()
    {
        var employee = CreateEmployee(firstName: "Иван", lastName: "Иванов");
        var spec = new EmployeeNameContainsSpecification("Иван");

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeNameContains_CaseInsensitive_ShouldReturnTrue()
    {
        var employee = CreateEmployee(firstName: "Ivan", lastName: "Ivanov");
        var spec = new EmployeeNameContainsSpecification("ivan");

        Assert.True(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeNameContains_NoMatch_ShouldReturnFalse()
    {
        var employee = CreateEmployee(firstName: "Иван", lastName: "Иванов");
        var spec = new EmployeeNameContainsSpecification("Петров");

        Assert.False(spec.IsSatisfiedBy(employee));
    }

    [Fact]
    public void EmployeeNameContains_EmptySearch_ShouldReturnTrue()
    {
        var employee = CreateEmployee();
        var spec = new EmployeeNameContainsSpecification("");

        Assert.True(spec.IsSatisfiedBy(employee));
    }
}
