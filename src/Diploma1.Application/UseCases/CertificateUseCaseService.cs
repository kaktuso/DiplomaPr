using Diploma1.Application.Common;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class CertificateUseCaseService : ICertificateUseCaseService
{
    private readonly ICertificateStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly INotificationGateway _notification;

    public CertificateUseCaseService(
        ICertificateStoreService store,
        IEmployeeService employeeService,
        INotificationGateway notification)
    {
        _store = store;
        _employeeService = employeeService;
        _notification = notification;
    }

    public async Task<UseCaseResult> SubmitAsync(string employeeUserName, string employeeEmail, string title, string comment, DateTime? expiryDate, string fileName, string contentType, byte[] fileContent)
    {
        _store.Add(new CertificateItem
        {
            EmployeeUserName = employeeUserName,
            EmployeeEmail = employeeEmail,
            Title = title,
            Comment = comment,
            Status = "Отправлено",
            ExpiryDate = expiryDate,
            FileContent = fileContent,
            FileName = fileName,
            ContentType = contentType
        });

        var engineers = (await _employeeService.GetAllAsync())
            .Where(x => x.Role == Role.SafetyEngineer || x.Role == Role.Administrator)
            .Select(x => x.Email)
            .Distinct()
            .ToList();

        foreach (var email in engineers)
        {
            await _notification.SendAsync(email, "Новая справка", $"Пользователь {employeeUserName} отправил новую справку: {title}");
        }

        return UseCaseResult.Success();
    }

    public async Task<UseCaseResult> ApproveAsync(Guid id)
    {
        if (!_store.SetStatus(id, "Подтверждена"))
            return UseCaseResult.Fail("Справка не найдена.");

        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is not null && !string.IsNullOrWhiteSpace(item.EmployeeEmail))
        {
            await _notification.SendAsync(item.EmployeeEmail,
                "Справка подтверждена",
                $"Ваша справка '{item.Title}' подтверждена инженером.");
        }

        return UseCaseResult.Success();
    }

    public Task<UseCaseResult> DeleteAsync(Guid id, string currentUserEmail, bool canDeleteAny)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null)
            return Task.FromResult(UseCaseResult.Fail("Справка не найдена."));

        if (!canDeleteAny && !string.Equals(item.EmployeeEmail, currentUserEmail, StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(UseCaseResult.Fail("Можно удалять только свои справки."));

        _store.Delete(id);
        return Task.FromResult(UseCaseResult.Success());
    }
}
