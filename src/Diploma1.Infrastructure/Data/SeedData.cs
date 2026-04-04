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

        await context.Database.MigrateAsync();
        await EnsureOperationalTablesAsync(context);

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

    private static async Task EnsureOperationalTablesAsync(AppDbContext context)
    {
        await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'[dbo].[MedicalCommissions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MedicalCommissions](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [CommissionType] nvarchar(128) NOT NULL,
        [EmployeeId] uniqueidentifier NOT NULL,
        [EmployeeName] nvarchar(256) NOT NULL,
        [EmployeeEmail] nvarchar(256) NOT NULL,
        [WorkplaceName] nvarchar(256) NOT NULL,
        [DoctorId] uniqueidentifier NOT NULL,
        [DoctorName] nvarchar(256) NOT NULL,
        [DoctorEmail] nvarchar(256) NOT NULL,
        [CommissionDate] datetime2 NOT NULL,
        [ConductedAt] datetime2 NULL,
        [NextDueDate] datetime2 NOT NULL,
        [HasViolations] bit NOT NULL,
        [Status] nvarchar(64) NOT NULL,
        [Result] nvarchar(256) NOT NULL,
        [Conclusion] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [FK_MedicalCommissions_Employees_EmployeeId] FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id]),
        CONSTRAINT [FK_MedicalCommissions_Employees_DoctorId] FOREIGN KEY([DoctorId]) REFERENCES [dbo].[Employees]([Id])
    );
    CREATE INDEX [IX_MedicalCommissions_EmployeeId] ON [dbo].[MedicalCommissions]([EmployeeId]);
    CREATE INDEX [IX_MedicalCommissions_DoctorId] ON [dbo].[MedicalCommissions]([DoctorId]);
END");

        await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'[dbo].[PpeInventories]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PpeInventories](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [InventoryType] nvarchar(128) NOT NULL,
        [Department] nvarchar(256) NOT NULL,
        [ResponsibleEmployeeId] uniqueidentifier NOT NULL,
        [ResponsibleName] nvarchar(256) NOT NULL,
        [ResponsibleEmail] nvarchar(256) NOT NULL,
        [InventoryDate] datetime2 NOT NULL,
        [TotalItems] int NOT NULL,
        [DefectiveItems] int NOT NULL,
        [Conclusion] nvarchar(max) NOT NULL,
        [IsCompleted] bit NOT NULL,
        [CompletedAt] datetime2 NULL,
        [CompletedBy] nvarchar(256) NULL,
        [ChecklistJson] nvarchar(max) NOT NULL,
        [ConfirmationsJson] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [FK_PpeInventories_Employees_ResponsibleEmployeeId] FOREIGN KEY([ResponsibleEmployeeId]) REFERENCES [dbo].[Employees]([Id])
    );
    CREATE INDEX [IX_PpeInventories_ResponsibleEmployeeId] ON [dbo].[PpeInventories]([ResponsibleEmployeeId]);
END");

        await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'[dbo].[Questions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Questions](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [Text] nvarchar(max) NOT NULL,
        [CorrectAnswer] nvarchar(32) NOT NULL,
        [Option1] nvarchar(512) NULL,
        [Option2] nvarchar(512) NULL,
        [Option3] nvarchar(512) NULL,
        [Option4] nvarchar(512) NULL,
        [CreatedAt] datetime2 NOT NULL
    );
END");

        await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'[dbo].[TestResults]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TestResults](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [EmployeeId] uniqueidentifier NOT NULL,
        [UserName] nvarchar(256) NOT NULL,
        [Correct] int NOT NULL,
        [Total] int NOT NULL,
        [Date] datetime2 NOT NULL,
        CONSTRAINT [FK_TestResults_Employees_EmployeeId] FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id])
    );
    CREATE INDEX [IX_TestResults_EmployeeId] ON [dbo].[TestResults]([EmployeeId]);
END");

        await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'[dbo].[MonitoringRecords]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[MonitoringRecords](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [EmployeeId] uniqueidentifier NOT NULL,
        [Date] datetime2 NOT NULL,
        [Temperature] float NOT NULL,
        [Illumination] float NOT NULL,
        [Noise] float NOT NULL,
        [Humidity] float NOT NULL,
        [HazardFactors] nvarchar(max) NULL,
        [IsViolation] bit NOT NULL,
        [ViolationDescription] nvarchar(max) NULL,
        CONSTRAINT [FK_MonitoringRecords_Employees_EmployeeId] FOREIGN KEY([EmployeeId]) REFERENCES [dbo].[Employees]([Id])
    );
    CREATE INDEX [IX_MonitoringRecords_EmployeeId] ON [dbo].[MonitoringRecords]([EmployeeId]);
END");

        await context.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'[dbo].[Certificates]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Certificates](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [EmployeeUserName] nvarchar(256) NOT NULL,
        [EmployeeEmail] nvarchar(256) NOT NULL,
        [Title] nvarchar(512) NOT NULL,
        [Comment] nvarchar(max) NOT NULL,
        [Status] nvarchar(128) NOT NULL,
        [FileName] nvarchar(512) NOT NULL,
        [ContentType] nvarchar(128) NOT NULL,
        [FileContent] varbinary(max) NOT NULL,
        [ExpiryDate] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL
    );
END

IF COL_LENGTH('dbo.MedicalCommissions', 'CommissionType') IS NULL
    ALTER TABLE [dbo].[MedicalCommissions] ADD [CommissionType] nvarchar(128) NOT NULL CONSTRAINT DF_MedicalCommissions_CommissionType DEFAULT N'Периодическая';
IF COL_LENGTH('dbo.TestResults', 'UserName') IS NULL
    ALTER TABLE [dbo].[TestResults] ADD [UserName] nvarchar(256) NOT NULL CONSTRAINT DF_TestResults_UserName DEFAULT N'';

IF COL_LENGTH('dbo.MedicalCommissions', 'EmployeeName') IS NULL
    ALTER TABLE [dbo].[MedicalCommissions] ADD [EmployeeName] nvarchar(256) NOT NULL CONSTRAINT DF_MedicalCommissions_EmployeeName DEFAULT N'';
IF COL_LENGTH('dbo.MedicalCommissions', 'EmployeeEmail') IS NULL
    ALTER TABLE [dbo].[MedicalCommissions] ADD [EmployeeEmail] nvarchar(256) NOT NULL CONSTRAINT DF_MedicalCommissions_EmployeeEmail DEFAULT N'';
IF COL_LENGTH('dbo.MedicalCommissions', 'WorkplaceName') IS NULL
    ALTER TABLE [dbo].[MedicalCommissions] ADD [WorkplaceName] nvarchar(256) NOT NULL CONSTRAINT DF_MedicalCommissions_WorkplaceName DEFAULT N'';
IF COL_LENGTH('dbo.MedicalCommissions', 'DoctorName') IS NULL
    ALTER TABLE [dbo].[MedicalCommissions] ADD [DoctorName] nvarchar(256) NOT NULL CONSTRAINT DF_MedicalCommissions_DoctorName DEFAULT N'';
IF COL_LENGTH('dbo.MedicalCommissions', 'DoctorEmail') IS NULL
    ALTER TABLE [dbo].[MedicalCommissions] ADD [DoctorEmail] nvarchar(256) NOT NULL CONSTRAINT DF_MedicalCommissions_DoctorEmail DEFAULT N'';

IF COL_LENGTH('dbo.PpeInventories', 'ResponsibleName') IS NULL
    ALTER TABLE [dbo].[PpeInventories] ADD [ResponsibleName] nvarchar(256) NOT NULL CONSTRAINT DF_PpeInventories_ResponsibleName DEFAULT N'';
IF COL_LENGTH('dbo.PpeInventories', 'ResponsibleEmail') IS NULL
    ALTER TABLE [dbo].[PpeInventories] ADD [ResponsibleEmail] nvarchar(256) NOT NULL CONSTRAINT DF_PpeInventories_ResponsibleEmail DEFAULT N'';
IF COL_LENGTH('dbo.PpeInventories', 'InventoryType') IS NULL
    ALTER TABLE [dbo].[PpeInventories] ADD [InventoryType] nvarchar(128) NOT NULL CONSTRAINT DF_PpeInventories_InventoryType DEFAULT N'Плановая';
IF COL_LENGTH('dbo.PpeInventories', 'ChecklistJson') IS NULL
    ALTER TABLE [dbo].[PpeInventories] ADD [ChecklistJson] nvarchar(max) NOT NULL CONSTRAINT DF_PpeInventories_ChecklistJson DEFAULT N'[]';
IF COL_LENGTH('dbo.PpeInventories', 'ConfirmationsJson') IS NULL
    ALTER TABLE [dbo].[PpeInventories] ADD [ConfirmationsJson] nvarchar(max) NOT NULL CONSTRAINT DF_PpeInventories_ConfirmationsJson DEFAULT N'[]';

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TestResults_EmployeeId' AND object_id = OBJECT_ID('dbo.TestResults'))
    CREATE INDEX [IX_TestResults_EmployeeId] ON [dbo].[TestResults]([EmployeeId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MedicalCommissions_EmployeeId' AND object_id = OBJECT_ID('dbo.MedicalCommissions'))
    CREATE INDEX [IX_MedicalCommissions_EmployeeId] ON [dbo].[MedicalCommissions]([EmployeeId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MedicalCommissions_DoctorId' AND object_id = OBJECT_ID('dbo.MedicalCommissions'))
    CREATE INDEX [IX_MedicalCommissions_DoctorId] ON [dbo].[MedicalCommissions]([DoctorId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PpeInventories_ResponsibleEmployeeId' AND object_id = OBJECT_ID('dbo.PpeInventories'))
    CREATE INDEX [IX_PpeInventories_ResponsibleEmployeeId] ON [dbo].[PpeInventories]([ResponsibleEmployeeId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MonitoringRecords_EmployeeId' AND object_id = OBJECT_ID('dbo.MonitoringRecords'))
    CREATE INDEX [IX_MonitoringRecords_EmployeeId] ON [dbo].[MonitoringRecords]([EmployeeId]);

IF OBJECT_ID(N'[dbo].[Briefings]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Briefings](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [Title] nvarchar(512) NOT NULL,
        [BriefingType] nvarchar(128) NOT NULL,
        [Department] nvarchar(256) NOT NULL,
        [Date] datetime2 NOT NULL,
        [Instructor] nvarchar(256) NOT NULL,
        [InstructorEmail] nvarchar(256) NOT NULL,
        [IsCompleted] bit NOT NULL,
        [CompletedAt] datetime2 NULL,
        [CompletedBy] nvarchar(256) NULL,
        [ChecklistJson] nvarchar(max) NOT NULL,
        [ConfirmationsJson] nvarchar(max) NOT NULL
    );
END

IF COL_LENGTH('dbo.Briefings', 'BriefingType') IS NULL
    ALTER TABLE [dbo].[Briefings] ADD [BriefingType] nvarchar(128) NOT NULL CONSTRAINT DF_Briefings_BriefingType DEFAULT N'Вводный';
IF COL_LENGTH('dbo.Briefings', 'ChecklistJson') IS NULL
    ALTER TABLE [dbo].[Briefings] ADD [ChecklistJson] nvarchar(max) NOT NULL CONSTRAINT DF_Briefings_ChecklistJson DEFAULT N'[]';
IF COL_LENGTH('dbo.Briefings', 'ConfirmationsJson') IS NULL
    ALTER TABLE [dbo].[Briefings] ADD [ConfirmationsJson] nvarchar(max) NOT NULL CONSTRAINT DF_Briefings_ConfirmationsJson DEFAULT N'[]';

UPDATE [dbo].[Attestations]
SET [NextAttemptDate] = DATEADD(day, 1, CAST(GETDATE() AS date))
WHERE [Status] = 2 AND [NextAttemptDate] IS NULL;
");
    }
}
