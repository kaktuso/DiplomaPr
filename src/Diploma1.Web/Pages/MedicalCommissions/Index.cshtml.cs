using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class MedicalCommissionsIndexModel : PageModel
{
    private readonly MedicalCommissionStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly IMonitoringService _monitoringService;
    private readonly IWorkplaceService _workplaceService;
    private readonly NotificationService _notificationService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ReportService _reportService;
    private readonly CertificateStoreService _certificateStore;

    public MedicalCommissionsIndexModel(
        MedicalCommissionStoreService store,
        IEmployeeService employeeService,
        IMonitoringService monitoringService,
        IWorkplaceService workplaceService,
        NotificationService notificationService,
        UserManager<ApplicationUser> userManager,
        ReportService reportService,
        CertificateStoreService certificateStore)
    {
        _store = store;
        _employeeService = employeeService;
        _monitoringService = monitoringService;
        _workplaceService = workplaceService;
        _notificationService = notificationService;
        _userManager = userManager;
        _reportService = reportService;
        _certificateStore = certificateStore;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new() { CommissionDate = DateTime.Today.AddDays(1) };

    public IReadOnlyList<MedicalCommissionItem> Items { get; set; } = Array.Empty<MedicalCommissionItem>();
    public List<Diploma1.Application.DTO.EmployeeDto> Employees { get; set; } = new();
    public List<Diploma1.Application.DTO.EmployeeDto> Doctors { get; set; } = new();
    public IReadOnlyList<CertificateItem> EmployeeCertificates { get; set; } = Array.Empty<CertificateItem>();
    public Guid? SelectedCommissionId { get; set; }

    [BindProperty]
    public ConductInputModel ConductInput { get; set; } = new() { ConductedAt = DateTime.Today };

    public class InputModel
    {
        public Guid EmployeeId { get; set; }
        public Guid DoctorId { get; set; }
        public DateTime CommissionDate { get; set; }
        public string Result { get; set; } = "Назначена";
    }

    public class ConductInputModel
    {
        public Guid CommissionId { get; set; }
        public DateTime ConductedAt { get; set; }
        public string Result { get; set; } = "Годен";
        public string? Conclusion { get; set; }
    }

    public async Task OnGetAsync()
    {
        var all = (await _employeeService.GetAllAsync()).ToList();
        Employees = all.Where(x => x.Role == Role.Employee).ToList();
        Doctors = all.Where(x => x.Role == Role.Doctor).ToList();
        Items = _store.GetAll();
    }

    public async Task<IActionResult> OnGetCertificatesAsync(Guid commissionId)
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        await OnGetAsync();

        var commission = _store.GetById(commissionId);
        if (commission is null)
            return RedirectToPage();

        SelectedCommissionId = commissionId;
        EmployeeCertificates = _certificateStore.GetAll()
            .Where(c => string.Equals(c.EmployeeEmail, commission.EmployeeEmail, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Page();
    }

    public IActionResult OnGetCertificateDownload(Guid commissionId, Guid certificateId)
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        var commission = _store.GetById(commissionId);
        if (commission is null)
            return NotFound();

        var cert = _certificateStore.GetAll().FirstOrDefault(c => c.Id == certificateId);
        if (cert is null || cert.FileContent.Length == 0)
            return NotFound();

        if (!string.Equals(cert.EmployeeEmail, commission.EmployeeEmail, StringComparison.OrdinalIgnoreCase))
            return Forbid();

        return File(cert.FileContent,
            string.IsNullOrWhiteSpace(cert.ContentType) ? "application/octet-stream" : cert.ContentType,
            cert.FileName);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        var allEmployees = (await _employeeService.GetAllAsync()).ToList();
        var allWorkplaces = (await _workplaceService.GetAllAsync()).ToDictionary(x => x.Id, x => x.Name);
        var employee = allEmployees.FirstOrDefault(x => x.Id == Input.EmployeeId);
        var doctor = allEmployees.FirstOrDefault(x => x.Id == Input.DoctorId && x.Role == Role.Doctor);
        if (employee is null || doctor is null)
        {
            await OnGetAsync();
            return Page();
        }

        var records = (await _monitoringService.GetAllAsync()).Where(x => x.EmployeeId == employee.Id).ToList();
        var hasViolations = records.Any(x => x.IsViolation);
        var nextDue = Input.CommissionDate.AddMonths(hasViolations ? 6 : 12);

        _store.AddOrUpdate(new MedicalCommissionItem
        {
            EmployeeId = employee.Id,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            EmployeeEmail = employee.Email,
            WorkplaceName = allWorkplaces.TryGetValue(employee.WorkplaceId, out var wp) ? wp : "-",
            HasViolations = hasViolations,
            DoctorName = $"{doctor.FirstName} {doctor.LastName}",
            DoctorEmail = doctor.Email,
            CommissionDate = Input.CommissionDate,
            NextDueDate = nextDue,
            Result = Input.Result
        });

        await _notificationService.SendAsync(employee.Email,
            "Назначена медкомиссия",
            $"Вам назначена медкомиссия на {Input.CommissionDate:dd.MM.yyyy}. Срок действия: {(hasViolations ? "6 месяцев" : "12 месяцев")}. Ответственный врач: {doctor.FirstName} {doctor.LastName}.");

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostConductAsync()
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        var commission = _store.GetById(ConductInput.CommissionId);
        if (commission is null)
            return NotFound();

        var currentUser = await _userManager.GetUserAsync(User);
        if (!string.Equals(currentUser?.Email, commission.DoctorEmail, StringComparison.OrdinalIgnoreCase)
            && !User.IsInRole("Administrator"))
        {
            return Forbid();
        }

        _store.Conduct(ConductInput.CommissionId, ConductInput.ConductedAt, ConductInput.Result, ConductInput.Conclusion);

        await _notificationService.SendAsync(commission.EmployeeEmail,
            "Результат медкомиссии",
            $"Медкомиссия от {ConductInput.ConductedAt:dd.MM.yyyy} проведена. Результат: {ConductInput.Result}. Заключение: {ConductInput.Conclusion}");

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        var commission = _store.GetById(id);
        if (commission is null)
            return RedirectToPage();

        var currentUser = await _userManager.GetUserAsync(User);
        if (!string.Equals(currentUser?.Email, commission.DoctorEmail, StringComparison.OrdinalIgnoreCase)
            && !User.IsInRole("Administrator"))
        {
            return Forbid();
        }

        _store.Delete(id);
        return RedirectToPage();
    }

    public IActionResult OnGetReportWord()
    {
        var file = _reportService.GenerateMedicalCommissionsWordReport(_store.GetAll().ToList());
        return File(file, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "Отчет_медкомиссии.docx");
    }

    public IActionResult OnGetReportExcel()
    {
        var file = _reportService.GenerateMedicalCommissionsExcelReport(_store.GetAll().ToList());
        return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Отчет_медкомиссии.xlsx");
    }
}
