using Diploma1.Application.Common;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class BriefingUseCaseService : IBriefingUseCaseService
{
    private readonly IBriefingStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly INotificationGateway _notification;

    public BriefingUseCaseService(
        IBriefingStoreService store,
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        INotificationGateway notification)
    {
        _store = store;
        _employeeService = employeeService;
        _departmentService = departmentService;
        _notification = notification;
    }

    public async Task<UseCaseResult> AssignAsync(string title, string briefingType, string department, DateTime date, Guid instructorId)
    {
        var allEmployees = (await _employeeService.GetAllAsync()).ToList();
        var instructor = allEmployees.FirstOrDefault(x => x.Id == instructorId);
        if (instructor is null)
            return UseCaseResult.Fail("Ответственный не найден.");

        var instructorName = $"{instructor.FirstName} {instructor.LastName}";
        var instructorEmail = instructor.Email;

        _store.Add(new BriefingItem
        {
            Title = title,
            BriefingType = briefingType,
            Department = department,
            Date = date,
            Instructor = instructorName,
            InstructorEmail = instructorEmail
        });

        var departments = (await _departmentService.GetAllAsync()).ToList();
        var selectedDepartmentId = departments
            .FirstOrDefault(d => string.Equals(d.Name, department, StringComparison.OrdinalIgnoreCase))?.Id;

        var targets = allEmployees
            .Where(x => !selectedDepartmentId.HasValue || x.DepartmentId == selectedDepartmentId.Value)
            .Select(x => x.Email)
            .Distinct()
            .ToList();

        foreach (var email in targets)
        {
            await _notification.SendAsync(email, "Назначен инструктаж",
                $"Назначен инструктаж '{title}' ({briefingType}) на {date:dd.MM.yyyy}. Ответственный: {instructorName}.");
        }

        if (!string.IsNullOrWhiteSpace(instructorEmail))
        {
            await _notification.SendAsync(instructorEmail, "Вы назначены ответственным за инструктаж",
                $"Вы назначены ответственным за инструктаж '{title}' ({briefingType}) на {date:dd.MM.yyyy}.");
        }

        return UseCaseResult.Success();
    }

    public async Task<UseCaseResult> CompleteAsync(Guid id, string currentUserEmail, string currentUserName, bool isAdmin)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return UseCaseResult.Fail("Инструктаж не найден.");

        var canComplete = string.Equals(item.InstructorEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase) || isAdmin;
        if (!canComplete)
            return UseCaseResult.Fail("Недостаточно прав для завершения инструктажа.");

        if (!item.Checklist.All(x => x.IsDone))
            return UseCaseResult.Fail("Нельзя завершить инструктаж: чек-лист заполнен не полностью.");

        _store.Complete(id, currentUserName);

        var targets = (await _employeeService.GetAllAsync())
            .Where(e => e.Role is Role.Administrator or Role.SafetyEngineer)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        await _notification.SendBulkAsync(targets,
            "Инструктаж завершен",
            $"Инструктаж '{item.Title}' завершен ответственным {item.Instructor}. Подтверждений участия: {item.Confirmations.Count}.");

        return UseCaseResult.Success();
    }

    public Task<UseCaseResult> UpdateChecklistAsync(Guid id, IReadOnlyList<bool> states, string currentUserEmail, bool isAdmin)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return Task.FromResult(UseCaseResult.Fail("Инструктаж не найден."));

        var canManage = string.Equals(item.InstructorEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase) || isAdmin;
        if (!canManage)
            return Task.FromResult(UseCaseResult.Fail("Недостаточно прав для изменения чек-листа."));

        _store.UpdateChecklist(id, states);
        return Task.FromResult(UseCaseResult.Success());
    }

    public Task<UseCaseResult> ConfirmParticipationAsync(Guid id, string userName, string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Task.FromResult(UseCaseResult.Fail("Не удалось определить email пользователя."));

        var ok = _store.ConfirmParticipation(id, userName, email);
        return Task.FromResult(ok ? UseCaseResult.Success() : UseCaseResult.Fail("Инструктаж не найден."));
    }
}
