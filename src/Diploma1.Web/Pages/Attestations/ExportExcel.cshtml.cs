using Diploma1.Application.Interfaces;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class ExportExcelModel : PageModel
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly ReportService _reportService;

    public ExportExcelModel(IAttestationService attestationService, IEmployeeService employeeService, ReportService reportService)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _reportService = reportService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var employees = (await _employeeService.GetAllAsync()).ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}");

        var data = attestations.Select(a => new AttestationReportData
        {
            EmployeeName = employees.TryGetValue(a.EmployeeId, out var name) ? name : a.EmployeeId.ToString(),
            Date = a.Date,
            Status = ToRussianStatus(a.Status.ToString())
        }).ToList();

        var file = _reportService.GenerateExcelReport(data);
        return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "AttestationsReport.xlsx");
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
