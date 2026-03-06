using Diploma1.Infrastructure.Identity;
using Diploma1.Infrastructure.Persistence;
using Diploma1.Domain.Entities;
using Diploma1.Domain.Enums;
using Diploma1.Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Diploma1.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Создать БД если не существует (вместо миграций)
        await context.Database.EnsureCreatedAsync();

        string[] roleNames = { "Administrator", "SafetyEngineer", "Employee", "Doctor" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
                await roleManager.CreateAsync(new ApplicationRole { Name = roleName });
        }

        // Админ
        if (await userManager.FindByNameAsync("admin") == null)
        {
            var admin = new ApplicationUser { UserName = "admin", Email = "admin@example.com", EmailConfirmed = true };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Administrator");
        }

        // Инженер
        if (await userManager.FindByNameAsync("engineer") == null)
        {
            var engineer = new ApplicationUser { UserName = "engineer", Email = "engineer@example.com", EmailConfirmed = true };
            await userManager.CreateAsync(engineer, "Engineer123!");
            await userManager.AddToRoleAsync(engineer, "SafetyEngineer");
        }

        // Сотрудник
        if (await userManager.FindByNameAsync("employee") == null)
        {
            var employee = new ApplicationUser { UserName = "employee", Email = "employee@example.com", EmailConfirmed = true };
            await userManager.CreateAsync(employee, "Employee123!");
            await userManager.AddToRoleAsync(employee, "Employee");
        }

        // Врач
        if (await userManager.FindByNameAsync("doctor") == null)
        {
            var doctor = new ApplicationUser { UserName = "doctor", Email = "doctor@example.com", EmailConfirmed = true };
            await userManager.CreateAsync(doctor, "Doctor123!");
            await userManager.AddToRoleAsync(doctor, "Doctor");
        }

        // Базовые доменные данные для корректной работы ролей/форм
        if (!await context.Departments.AnyAsync())
        {
            var department = new Department
            {
                Id = Guid.NewGuid(),
                Name = "Производственный отдел"
            };

            var workplace = new Workplace
            {
                Id = Guid.NewGuid(),
                Name = "Основное рабочее место",
                Type = WorkplaceType.Office,
                DepartmentId = department.Id
            };

            var engineerEntity = new Employee
            {
                Id = Guid.NewGuid(),
                FullName = new FullName("Иван", "Инженеров"),
                Email = Diploma1.Domain.ValueObjects.Email.Create("engineer@example.com"),
                Position = "Инженер по охране труда",
                DepartmentId = department.Id,
                WorkplaceId = workplace.Id,
                Role = Role.SafetyEngineer
            };

            var employeeEntity = new Employee
            {
                Id = Guid.NewGuid(),
                FullName = new FullName("Петр", "Сотрудников"),
                Email = Diploma1.Domain.ValueObjects.Email.Create("employee@example.com"),
                Position = "Оператор",
                DepartmentId = department.Id,
                WorkplaceId = workplace.Id,
                Role = Role.Employee,
                AssignedEngineerId = engineerEntity.Id
            };

            var adminEntity = new Employee
            {
                Id = Guid.NewGuid(),
                FullName = new FullName("Анна", "Администраторова"),
                Email = Diploma1.Domain.ValueObjects.Email.Create("admin@example.com"),
                Position = "Администратор",
                DepartmentId = department.Id,
                WorkplaceId = workplace.Id,
                Role = Role.Administrator
            };

            var doctorEntity = new Employee
            {
                Id = Guid.NewGuid(),
                FullName = new FullName("Ольга", "Врачева"),
                Email = Diploma1.Domain.ValueObjects.Email.Create("doctor@example.com"),
                Position = "Врач",
                DepartmentId = department.Id,
                WorkplaceId = workplace.Id,
                Role = Role.Doctor
            };

            await context.Departments.AddAsync(department);
            await context.Workplaces.AddAsync(workplace);
            await context.Employees.AddRangeAsync(engineerEntity, employeeEntity, adminEntity, doctorEntity);
            await context.SaveChangesAsync();
        }
    }
}
