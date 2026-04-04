using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class AssignAttestationModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IAttestationService _attestationService;
    private readonly IAttestationUseCaseService _useCase;

    public AssignAttestationModel(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        IAttestationService attestationService,
        IAttestationUseCaseService useCase)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _attestationService = attestationService;
        _useCase = useCase;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new() { Date = DateTime.Today.AddDays(1) };

    public List<EmployeeDto> Employees { get; set; } = new();
    public List<EmployeeDto> Engineers { get; set; } = new();
    public List<DepartmentDto> Departments { get; set; } = new();
    public Dictionary<Guid, DateTime> EmployeeValidUntilDates { get; set; } = new();

    public class InputModel
    {
        public List<Guid> EmployeeIds { get; set; } = new();
        public List<Guid> DepartmentIds { get; set; } = new();
        public Guid? ResponsibleEngineerId { get; set; }
        [Required]
        public DateTime Date { get; set; }
        public bool PrioritizeByExpiry { get; set; }
    }

    public async Task OnGetAsync()
    {
        var all = (await _employeeService.GetAllAsync()).ToList();
        Employees = all;
        Engineers = all.Where(x => x.Role == Role.SafetyEngineer || x.Role == Role.Administrator).ToList();
        Departments = (await _departmentService.GetAllAsync()).ToList();

        EmployeeValidUntilDates = (await _attestationService.GetAllAsync())
            .Where(a => a.Status == AttestationStatus.Passed)
            .GroupBy(a => a.EmployeeId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(a => a.Date)
                    .Select(a => a.Date.AddYears(1))
                    .First());
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var result = await _useCase.AssignAsync(
            Input.EmployeeIds,
            Input.DepartmentIds,
            Input.ResponsibleEngineerId,
            Input.Date,
            Input.PrioritizeByExpiry);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось назначить аттестации.");
            await OnGetAsync();
            return Page();
        }

        return RedirectToPage("/Attestations/Index");
    }
}
