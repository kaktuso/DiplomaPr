using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;

namespace Diploma1.Web.Services;

public class AutomaticReportsJob
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly ReportService _reportService;
    private readonly NotificationService _notificationService;
    private readonly IWebHostEnvironment _environment;

    public AutomaticReportsJob(
        IAttestationService attestationService,
        IEmployeeService employeeService,
        ReportService reportService,
        NotificationService notificationService,
        IWebHostEnvironment environment)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _reportService = reportService;
        _notificationService = notificationService;
        _environment = environment;
    }

    public async Task GenerateDailyReportsAsync()
    {
        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}");

        var data = attestations.Select(a => new AttestationReportData
        {
            EmployeeName = employees.TryGetValue(a.EmployeeId, out var name) ? name : a.EmployeeId.ToString(),
            Date = a.Date,
            Status = ToRussianStatus(a.Status.ToString())
        }).ToList();

        var reportsDir = Path.Combine(_environment.ContentRootPath, "App_Data", "Reports");
        Directory.CreateDirectory(reportsDir);

        var date = DateTime.Now.ToString("yyyyMMdd");
        var wordPath = Path.Combine(reportsDir, $"attestations_{date}.docx");
        var excelPath = Path.Combine(reportsDir, $"attestations_{date}.xlsx");

        await File.WriteAllBytesAsync(wordPath, _reportService.GenerateWordReport(data));
        await File.WriteAllBytesAsync(excelPath, _reportService.GenerateExcelReport(data));

        var recipients = (await _employeeService.GetAllAsync())
            .Where(x => x.Role is Role.SafetyEngineer or Role.Administrator)
            .Select(x => x.Email)
            .Distinct()
            .ToList();

        var body = $"Автоматический ежедневный отчет сформирован.<br/>" +
                   $"Word: {Path.GetFileName(wordPath)}<br/>Excel: {Path.GetFileName(excelPath)}";

        await _notificationService.SendBulkAsync(recipients, "Ежедневный отчет по аттестациям", body);
    }

    private static string ToRussianStatus(string status) => status switch
    {
        "InProgress" => "В процессе",
        "Passed" => "Пройдена",
        "Failed" => "Не пройдена",
        "Expired" => "Просрочена",
        _ => status
    };
}
