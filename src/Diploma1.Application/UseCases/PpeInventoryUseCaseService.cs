using Diploma1.Application.Common;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class PpeInventoryUseCaseService : IPpeInventoryUseCaseService
{
    private readonly IPpeInventoryStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly INotificationGateway _notification;

    public PpeInventoryUseCaseService(
        IPpeInventoryStoreService store,
        IEmployeeService employeeService,
        INotificationGateway notification)
    {
        _store = store;
        _employeeService = employeeService;
        _notification = notification;
    }

    public async Task<UseCaseResult> CreateAsync(string inventoryType, string department, Guid responsibleId, DateTime inventoryDate)
    {
        var responsible = (await _employeeService.GetAllAsync())
            .FirstOrDefault(x => x.Id == responsibleId && x.Role is Role.SafetyEngineer or Role.Administrator);

        if (responsible is null)
            return UseCaseResult.Fail("Ответственный не найден или не имеет нужной роли.");

        _store.Add(new PpeInventoryItem
        {
            InventoryType = inventoryType,
            Department = department,
            ResponsibleEmployeeId = responsible.Id,
            ResponsibleName = $"{responsible.FirstName} {responsible.LastName}",
            ResponsibleEmail = responsible.Email,
            InventoryDate = inventoryDate,
            TotalItems = 0,
            DefectiveItems = 0,
            Conclusion = string.Empty
        });

        await _notification.SendAsync(responsible.Email,
            "Назначены ответственным за инвентаризацию СИЗ",
            $"Вы назначены ответственным за инвентаризацию СИЗ ({inventoryType}, {department}) на {inventoryDate:dd.MM.yyyy}.");

        return UseCaseResult.Success();
    }

    public async Task<UseCaseResult> CompleteAsync(Guid id, string currentUserEmail, string currentUserName, bool isAdmin)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return UseCaseResult.Fail("Инвентаризация не найдена.");

        var canComplete = string.Equals(item.ResponsibleEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase) || isAdmin;
        if (!canComplete)
            return UseCaseResult.Fail("Недостаточно прав для завершения инвентаризации.");

        if (!item.Checklist.All(x => x.IsDone))
            return UseCaseResult.Fail("Нельзя завершить инвентаризацию: чек-лист заполнен не полностью.");

        _store.Complete(id, currentUserName);

        var targets = (await _employeeService.GetAllAsync())
            .Where(e => e.Role is Role.Administrator or Role.SafetyEngineer)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        await _notification.SendBulkAsync(targets,
            "Инвентаризация СИЗ завершена",
            $"Инвентаризация СИЗ по отделу '{item.Department}' завершена ответственным {item.ResponsibleName}. Подтверждений участия: {item.Confirmations.Count}.");

        return UseCaseResult.Success();
    }

    public Task<UseCaseResult> UpdateProgressAsync(Guid id, IReadOnlyList<bool> states, int totalItems, int defectiveItems, string conclusion, string currentUserEmail, bool isAdmin)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return Task.FromResult(UseCaseResult.Fail("Инвентаризация не найдена."));

        var canManage = string.Equals(item.ResponsibleEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase) || isAdmin;
        if (!canManage)
            return Task.FromResult(UseCaseResult.Fail("Недостаточно прав для изменения чек-листа."));

        if (totalItems < 0 || defectiveItems < 0)
            return Task.FromResult(UseCaseResult.Fail("Количество СИЗ не может быть отрицательным."));

        if (defectiveItems > totalItems)
            return Task.FromResult(UseCaseResult.Fail("Количество негодных СИЗ не может превышать общее количество."));

        _store.UpdateChecklist(id, states);
        _store.UpdateExecutionData(id, totalItems, defectiveItems, conclusion ?? string.Empty);
        return Task.FromResult(UseCaseResult.Success());
    }

    public Task<UseCaseResult> ConfirmParticipationAsync(Guid id, string userName, string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Task.FromResult(UseCaseResult.Fail("Не удалось определить email пользователя."));

        var ok = _store.ConfirmParticipation(id, userName, email);
        return Task.FromResult(ok ? UseCaseResult.Success() : UseCaseResult.Fail("Инвентаризация не найдена."));
    }

    public UseCaseResult Delete(Guid id, string currentUserEmail, bool isAdmin)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return UseCaseResult.Success();

        var canDelete = string.Equals(item.ResponsibleEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase) || isAdmin;
        if (!canDelete)
            return UseCaseResult.Fail("Недостаточно прав для удаления инвентаризации.");

        _store.Delete(id);
        return UseCaseResult.Success();
    }
}
