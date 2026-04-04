using Diploma1.Application.Common;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class MedicalCommissionUseCaseService : IMedicalCommissionUseCaseService
{
    private readonly IMedicalCommissionStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly IMonitoringService _monitoringService;
    private readonly IWorkplaceService _workplaceService;
    private readonly ICertificateStoreService _certificateStore;
    private readonly INotificationGateway _notification;

    public MedicalCommissionUseCaseService(
        IMedicalCommissionStoreService store,
        IEmployeeService employeeService,
        IMonitoringService monitoringService,
        IWorkplaceService workplaceService,
        ICertificateStoreService certificateStore,
        INotificationGateway notification)
    {
        _store = store;
        _employeeService = employeeService;
        _monitoringService = monitoringService;
        _workplaceService = workplaceService;
        _certificateStore = certificateStore;
        _notification = notification;
    }

    public async Task<UseCaseResult> AssignAsync(Guid employeeId, Guid doctorId, string commissionType, DateTime commissionDate, string result)
    {
        var allEmployees = (await _employeeService.GetAllAsync()).ToList();
        var allWorkplaces = (await _workplaceService.GetAllAsync()).ToDictionary(x => x.Id, x => x.Name);

        var employee = allEmployees.FirstOrDefault(x => x.Id == employeeId);
        var doctor = allEmployees.FirstOrDefault(x => x.Id == doctorId && x.Role == Role.Doctor);
        if (employee is null || doctor is null)
            return UseCaseResult.Fail("Сотрудник или врач не найден.");

        var records = (await _monitoringService.GetAllAsync()).Where(x => x.EmployeeId == employee.Id).ToList();
        var hasViolations = records.Any(x => x.IsViolation);
        var nextDue = commissionDate.AddMonths(hasViolations ? 6 : 12);

        _store.AddOrUpdate(new MedicalCommissionItem
        {
            CommissionType = commissionType,
            EmployeeId = employee.Id,
            DoctorId = doctor.Id,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            EmployeeEmail = employee.Email,
            WorkplaceName = allWorkplaces.TryGetValue(employee.WorkplaceId, out var wp) ? wp : "-",
            HasViolations = hasViolations,
            DoctorName = $"{doctor.FirstName} {doctor.LastName}",
            DoctorEmail = doctor.Email,
            CommissionDate = commissionDate,
            NextDueDate = nextDue,
            Result = result,
            Status = "Назначена"
        });

        await _notification.SendAsync(employee.Email,
            "Назначена медкомиссия",
            $"Вам назначена медкомиссия ({commissionType}) на {commissionDate:dd.MM.yyyy}. Срок действия: {(hasViolations ? "6 месяцев" : "12 месяцев")}. Ответственный врач: {doctor.FirstName} {doctor.LastName}.");

        return UseCaseResult.Success();
    }

    public Task<UseCaseResult<IReadOnlyList<CertificateItem>>> GetCertificatesAsync(Guid commissionId)
    {
        var commission = _store.GetById(commissionId);
        if (commission is null)
            return Task.FromResult(UseCaseResult<IReadOnlyList<CertificateItem>>.Fail("Медкомиссия не найдена."));

        var certificates = _certificateStore.GetAll()
            .Where(c => string.Equals(c.EmployeeEmail, commission.EmployeeEmail, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Task.FromResult(UseCaseResult<IReadOnlyList<CertificateItem>>.Success(certificates));
    }

    public async Task<UseCaseResult> ConductAsync(Guid commissionId, DateTime conductedAt, string result, string? conclusion, string currentUserEmail, bool isAdmin)
    {
        var commission = _store.GetById(commissionId);
        if (commission is null)
            return UseCaseResult.Fail("Медкомиссия не найдена.");

        if (!isAdmin && !string.Equals(currentUserEmail, commission.DoctorEmail, StringComparison.OrdinalIgnoreCase))
            return UseCaseResult.Fail("Провести комиссию может только назначенный врач.");

        _store.Conduct(commissionId, conductedAt, result, conclusion);

        await _notification.SendAsync(commission.EmployeeEmail,
            "Результат медкомиссии",
            $"Медкомиссия от {conductedAt:dd.MM.yyyy} проведена. Результат: {result}. Заключение: {conclusion}");

        return UseCaseResult.Success();
    }

    public Task<UseCaseResult> DeleteAsync(Guid commissionId, string currentUserEmail, bool isAdmin)
    {
        var commission = _store.GetById(commissionId);
        if (commission is null)
            return Task.FromResult(UseCaseResult.Success());

        if (!isAdmin && !string.Equals(currentUserEmail, commission.DoctorEmail, StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(UseCaseResult.Fail("Удалить комиссию может только назначенный врач."));

        _store.Delete(commissionId);
        return Task.FromResult(UseCaseResult.Success());
    }
}
