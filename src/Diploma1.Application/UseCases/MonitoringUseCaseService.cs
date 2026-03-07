using Diploma1.Application.Common;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class MonitoringUseCaseService : IMonitoringUseCaseService
{
    private readonly IMonitoringService _monitoringService;
    private readonly IEmployeeService _employeeService;
    private readonly INotificationGateway _notification;

    public MonitoringUseCaseService(
        IMonitoringService monitoringService,
        IEmployeeService employeeService,
        INotificationGateway notification)
    {
        _monitoringService = monitoringService;
        _employeeService = employeeService;
        _notification = notification;
    }

    public async Task<UseCaseResult> CreateRecordAsync(
        double temperature,
        double illumination,
        double noise,
        double humidity,
        string? hazardFactors,
        double minTemp,
        double maxTemp,
        double minIllum,
        double maxNoise,
        double minHumidity,
        double maxHumidity,
        string? currentUserEmail)
    {
        bool isViolation = temperature < minTemp || temperature > maxTemp ||
                           illumination < minIllum ||
                           noise > maxNoise ||
                           humidity < minHumidity || humidity > maxHumidity;

        string violationDesc = string.Empty;
        if (isViolation)
        {
            var violations = new List<string>();
            if (temperature < minTemp || temperature > maxTemp)
                violations.Add($"Температура ({temperature}°C) вне нормы ({minTemp}-{maxTemp}°C)");
            if (illumination < minIllum)
                violations.Add($"Освещённость ({illumination} лк) ниже нормы (≥{minIllum} лк)");
            if (noise > maxNoise)
                violations.Add($"Шум ({noise} дБ) выше нормы (≤{maxNoise} дБ)");
            if (humidity < minHumidity || humidity > maxHumidity)
                violations.Add($"Влажность ({humidity}%) вне нормы ({minHumidity}-{maxHumidity}%)");
            violationDesc = string.Join("; ", violations);
        }

        var employees = (await _employeeService.GetAllAsync()).ToList();
        var currentEmployee = employees.FirstOrDefault(e =>
            !string.IsNullOrWhiteSpace(currentUserEmail) &&
            string.Equals(e.Email, currentUserEmail, StringComparison.OrdinalIgnoreCase));

        currentEmployee ??= employees.FirstOrDefault(e => e.Role == Role.Employee)
            ?? employees.FirstOrDefault();

        if (currentEmployee is null)
            return UseCaseResult.Fail("Не найден сотрудник для сохранения записи мониторинга.");

        await _monitoringService.CreateAsync(new MonitoringRecordDto
        {
            EmployeeId = currentEmployee.Id,
            Date = DateTime.Now,
            Temperature = temperature,
            Illumination = illumination,
            Noise = noise,
            Humidity = humidity,
            HazardFactors = hazardFactors,
            IsViolation = isViolation,
            ViolationDescription = violationDesc
        });

        var engineers = employees
            .Where(e => e.Role == Role.SafetyEngineer || e.Role == Role.Administrator)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        var subject = isViolation ? "Нарушение условий труда" : "Новая запись мониторинга";
        var body = $"Сотрудник {currentEmployee.FirstName} {currentEmployee.LastName} отправил запись мониторинга. " +
                   $"Температура: {temperature}, Освещенность: {illumination}, Шум: {noise}, Влажность: {humidity}." +
                   (isViolation ? $" Обнаружены нарушения: {violationDesc}" : string.Empty);

        foreach (var email in engineers)
        {
            await _notification.SendAsync(email, subject, body);
        }

        return UseCaseResult.Success();
    }
}
