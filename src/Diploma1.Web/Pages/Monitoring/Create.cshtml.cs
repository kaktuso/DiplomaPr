using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

public class CreateMonitoringModel : PageModel
{
    private readonly IMonitoringService _monitoringService;
    private readonly IEmployeeService _employeeService;
    private readonly NotificationService _notificationService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _config;
    public CreateMonitoringModel(
        IMonitoringService monitoringService,
        IEmployeeService employeeService,
        NotificationService notificationService,
        UserManager<ApplicationUser> userManager,
        IConfiguration config)
    {
        _monitoringService = monitoringService;
        _employeeService = employeeService;
        _notificationService = notificationService;
        _userManager = userManager;
        _config = config;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();
    public string? ValidationMessage { get; set; }

    public class InputModel
    {
        public double Temperature { get; set; }
        public double Illumination { get; set; }
        public double Noise { get; set; }
        public double Humidity { get; set; }
        public string? HazardFactors { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        // Проверка нормативов РБ
        var minTemp = _config.GetValue<double>("BelarusNorms:MinTemperature");
        var maxTemp = _config.GetValue<double>("BelarusNorms:MaxTemperature");
        var minIllum = _config.GetValue<double>("BelarusNorms:MinIllumination");
        var maxNoise = _config.GetValue<double>("BelarusNorms:MaxNoise");
        var minHum = _config.GetValue<double>("BelarusNorms:MinHumidity");
        var maxHum = _config.GetValue<double>("BelarusNorms:MaxHumidity");

        bool isViolation = Input.Temperature < minTemp || Input.Temperature > maxTemp ||
                           Input.Illumination < minIllum ||
                           Input.Noise > maxNoise ||
                           Input.Humidity < minHum || Input.Humidity > maxHum;

        string violationDesc = "";
        if (isViolation)
        {
            var violations = new List<string>();
            if (Input.Temperature < minTemp || Input.Temperature > maxTemp)
                violations.Add($"Температура ({Input.Temperature}°C) вне нормы ({minTemp}-{maxTemp}°C)");
            if (Input.Illumination < minIllum)
                violations.Add($"Освещённость ({Input.Illumination} лк) ниже нормы (≥{minIllum} лк)");
            if (Input.Noise > maxNoise)
                violations.Add($"Шум ({Input.Noise} дБ) выше нормы (≤{maxNoise} дБ)");
            if (Input.Humidity < minHum || Input.Humidity > maxHum)
                violations.Add($"Влажность ({Input.Humidity}%) вне нормы ({minHum}-{maxHum}%)");
            violationDesc = string.Join("; ", violations);
        }

        var employees = (await _employeeService.GetAllAsync()).ToList();
        var currentUser = await _userManager.GetUserAsync(User);
        var currentEmail = currentUser?.Email;
        var currentEmployee = employees.FirstOrDefault(e =>
            string.Equals(e.Email, currentEmail, StringComparison.OrdinalIgnoreCase));

        // fallback: для тестового запуска берем первого сотрудника
        currentEmployee ??= employees.FirstOrDefault(e => e.Role == Role.Employee)
            ?? employees.FirstOrDefault();

        if (currentEmployee is null)
        {
            ValidationMessage = "Не найден сотрудник для сохранения записи мониторинга.";
            return Page();
        }

        var dto = new MonitoringRecordDto
        {
            EmployeeId = currentEmployee.Id,
            Date = DateTime.Now,
            Temperature = Input.Temperature,
            Illumination = Input.Illumination,
            Noise = Input.Noise,
            Humidity = Input.Humidity,
            HazardFactors = Input.HazardFactors,
            IsViolation = isViolation,
            ViolationDescription = violationDesc
        };

        await _monitoringService.CreateAsync(dto);

        var engineers = employees
            .Where(e => e.Role == Role.SafetyEngineer || e.Role == Role.Administrator)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        var subject = isViolation ? "Нарушение условий труда" : "Новая запись мониторинга";
        var body = $"Сотрудник {currentEmployee.FirstName} {currentEmployee.LastName} отправил запись мониторинга. " +
                   $"Температура: {Input.Temperature}, Освещенность: {Input.Illumination}, Шум: {Input.Noise}, Влажность: {Input.Humidity}." +
                   (isViolation ? $" Обнаружены нарушения: {violationDesc}" : string.Empty);

        foreach (var email in engineers)
        {
            await _notificationService.SendAsync(email, subject, body);
        }

        // Если нарушение - отправить уведомление инженеру (через Hangfire)
        if (isViolation)
        {
            ValidationMessage = "⚠️ Обнаружено нарушение нормативов! Уведомление отправлено инженеру.";
        }

        return RedirectToPage("/Monitoring/Index");
    }
}
