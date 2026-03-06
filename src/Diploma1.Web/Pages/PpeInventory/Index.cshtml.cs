using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class PpeInventoryIndexModel : PageModel
{
    private readonly PpeInventoryStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly NotificationService _notificationService;
    private readonly ReportService _reportService;

    public PpeInventoryIndexModel(
        PpeInventoryStoreService store,
        IEmployeeService employeeService,
        NotificationService notificationService,
        ReportService reportService)
    {
        _store = store;
        _employeeService = employeeService;
        _notificationService = notificationService;
        _reportService = reportService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new() { InventoryDate = DateTime.Today };

    public IReadOnlyList<PpeInventoryItem> Items { get; set; } = Array.Empty<PpeInventoryItem>();
    public List<Diploma1.Application.DTO.EmployeeDto> Responsibles { get; set; } = new();

    public class InputModel
    {
        public string Department { get; set; } = string.Empty;
        public Guid ResponsibleId { get; set; }
        public DateTime InventoryDate { get; set; }
        public int TotalItems { get; set; }
        public int DefectiveItems { get; set; }
        public string Conclusion { get; set; } = string.Empty;
    }

    public async Task OnGetAsync()
    {
        Items = _store.GetAll();
        Responsibles = (await _employeeService.GetAllAsync())
            .Where(x => x.Role is Role.SafetyEngineer or Role.Administrator)
            .ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        var responsible = (await _employeeService.GetAllAsync()).FirstOrDefault(x => x.Id == Input.ResponsibleId);
        if (responsible is null)
        {
            await OnGetAsync();
            return Page();
        }

        _store.Add(new PpeInventoryItem
        {
            Department = Input.Department,
            ResponsibleName = $"{responsible.FirstName} {responsible.LastName}",
            ResponsibleEmail = responsible.Email,
            InventoryDate = Input.InventoryDate,
            TotalItems = Input.TotalItems,
            DefectiveItems = Input.DefectiveItems,
            Conclusion = Input.Conclusion
        });

        await _notificationService.SendAsync(responsible.Email,
            "Назначены ответственным за инвентаризацию СИЗ",
            $"Вы назначены ответственным за инвентаризацию СИЗ ({Input.Department}) на {Input.InventoryDate:dd.MM.yyyy}.");

        return RedirectToPage();
    }

    public IActionResult OnGetReportWord()
    {
        var file = _reportService.GeneratePpeInventoryWordReport(_store.GetAll().ToList());
        return File(file, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "Отчет_инвентаризация_СИЗ.docx");
    }

    public IActionResult OnGetReportExcel()
    {
        var file = _reportService.GeneratePpeInventoryExcelReport(_store.GetAll().ToList());
        return File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Отчет_инвентаризация_СИЗ.xlsx");
    }
}
