using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;

namespace Diploma1.Web.Services;

public class NotificationSchedulerJob
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly ICertificateStoreService _certificateStore;
    private readonly NotificationService _notificationService;

    public NotificationSchedulerJob(
        IAttestationService attestationService,
        IEmployeeService employeeService,
        ICertificateStoreService certificateStore,
        NotificationService notificationService)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _certificateStore = certificateStore;
        _notificationService = notificationService;
    }

    public async Task SendExpiryNotificationsAsync()
    {
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id);
        var engineers = employees.Values
            .Where(e => e.Role == Role.SafetyEngineer || e.Role == Role.Administrator)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        var attestations = await _attestationService.GetAllAsync();
        var now = DateTime.UtcNow;

        foreach (var att in attestations.Where(a => a.Status == AttestationStatus.Passed))
        {
            var expiry = att.Date.AddYears(1);
            var days = (expiry - now).TotalDays;
            if (days is > 0 and <= 30 && employees.TryGetValue(att.EmployeeId, out var employee))
            {
                await _notificationService.SendAsync(employee.Email,
                    "Срок аттестации скоро истекает",
                    $"Ваша аттестация истекает {expiry:dd.MM.yyyy}. Запланируйте повторную аттестацию.");
            }
        }

        foreach (var cert in _certificateStore.GetAll().Where(c => c.Status == "Подтверждена" && c.ExpiryDate.HasValue))
        {
            var days = (cert.ExpiryDate!.Value.Date - now.Date).TotalDays;
            if (days is > 0 and <= 30)
            {
                if (!string.IsNullOrWhiteSpace(cert.EmployeeEmail))
                {
                    await _notificationService.SendAsync(cert.EmployeeEmail,
                        "Срок действия справки скоро истекает",
                        $"Справка '{cert.Title}' истекает {cert.ExpiryDate:dd.MM.yyyy}.");
                }

                foreach (var email in engineers)
                {
                    await _notificationService.SendAsync(email,
                        "Справка сотрудника скоро истекает",
                        $"Справка '{cert.Title}' пользователя {cert.EmployeeUserName} истекает {cert.ExpiryDate:dd.MM.yyyy}.");
                }
            }
        }
    }
}
