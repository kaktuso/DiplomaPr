using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class MedicalCommissionsIndexModel : PagedPageModel
{
    private readonly IMedicalCommissionStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ReportService _reportService;
    private readonly IMedicalCommissionUseCaseService _useCase;
    private readonly ICertificateStoreService _certificateStore;

    public MedicalCommissionsIndexModel(
        IMedicalCommissionStoreService store,
        IEmployeeService employeeService,
        UserManager<ApplicationUser> userManager,
        ReportService reportService,
        IMedicalCommissionUseCaseService useCase,
        ICertificateStoreService certificateStore)
    {
        _store = store;
        _employeeService = employeeService;
        _userManager = userManager;
        _reportService = reportService;
        _useCase = useCase;
        _certificateStore = certificateStore;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new() { CommissionDate = DateTime.Today.AddDays(1) };

    public IReadOnlyList<MedicalCommissionItem> ActiveItems { get; set; } = Array.Empty<MedicalCommissionItem>();
    public IReadOnlyList<MedicalCommissionItem> ConductedItems { get; set; } = Array.Empty<MedicalCommissionItem>();
    public List<string> CommissionTypes { get; } = new() { "Предварительная", "Периодическая", "Внеочередная" };
    public List<Diploma1.Application.DTO.EmployeeDto> Employees { get; set; } = new();
    public List<Diploma1.Application.DTO.EmployeeDto> Doctors { get; set; } = new();
    public IReadOnlyList<CertificateItem> EmployeeCertificates { get; set; } = Array.Empty<CertificateItem>();
    public Guid? SelectedCommissionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CommissionTypeFilter { get; set; }

    private const int PageSize = 10;

    [BindProperty]
    public ConductInputModel ConductInput { get; set; } = new() { ConductedAt = DateTime.Today };

    public class InputModel
    {
        public Guid EmployeeId { get; set; }
        public Guid DoctorId { get; set; }
        public string CommissionType { get; set; } = "Периодическая";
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
        Employees = all;
        Doctors = all.Where(x => x.Role == Role.Doctor).ToList();
        var items = _store.GetAll()
            .Where(x => (string.IsNullOrWhiteSpace(Search)
                        || x.EmployeeName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || x.DoctorName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || x.WorkplaceName.Contains(Search, StringComparison.OrdinalIgnoreCase))
                       && (string.IsNullOrWhiteSpace(StatusFilter)
                           || string.Equals(x.Status, StatusFilter, StringComparison.OrdinalIgnoreCase))
                       && (string.IsNullOrWhiteSpace(CommissionTypeFilter)
                           || string.Equals(x.CommissionType, CommissionTypeFilter, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        var active = items.Where(x => !string.Equals(x.Status, "Проведена", StringComparison.OrdinalIgnoreCase)).ToList();
        var conducted = items.Where(x => string.Equals(x.Status, "Проведена", StringComparison.OrdinalIgnoreCase)).ToList();

        var paged = ApplyPaging(items, PageSize).Select(x => x.Id).ToHashSet();
        ActiveItems = active.Where(x => paged.Contains(x.Id)).ToList();
        ConductedItems = conducted.Where(x => paged.Contains(x.Id)).ToList();
    }

    public async Task<IActionResult> OnGetCertificatesAsync(Guid commissionId)
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        await OnGetAsync();

        var certificatesResult = await _useCase.GetCertificatesAsync(commissionId);
        if (!certificatesResult.IsSuccess)
            return RedirectToPage();

        SelectedCommissionId = commissionId;
        EmployeeCertificates = certificatesResult.Value ?? Array.Empty<CertificateItem>();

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

        var result = await _useCase.AssignAsync(Input.EmployeeId, Input.DoctorId, Input.CommissionType, Input.CommissionDate, Input.Result);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось назначить медкомиссию.");
            await OnGetAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostConductAsync()
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        var currentUser = await _userManager.GetUserAsync(User);
        var result = await _useCase.ConductAsync(
            ConductInput.CommissionId,
            ConductInput.ConductedAt,
            ConductInput.Result,
            ConductInput.Conclusion,
            currentUser?.Email ?? string.Empty,
            User.IsInRole("Administrator"));

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось провести медкомиссию.");
            await OnGetAsync();
            return Page();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        if (!User.IsInRole("Doctor"))
            return Forbid();

        var currentUser = await _userManager.GetUserAsync(User);
        var result = await _useCase.DeleteAsync(
            id,
            currentUser?.Email ?? string.Empty,
            User.IsInRole("Administrator"));

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось удалить медкомиссию.");
            await OnGetAsync();
            return Page();
        }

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
