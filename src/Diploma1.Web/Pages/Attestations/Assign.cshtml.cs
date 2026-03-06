using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class AssignAttestationModel : PageModel
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly NotificationService _notificationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AssignAttestationModel(
        IAttestationService attestationService,
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        NotificationService notificationService,
        UserManager<ApplicationUser> userManager)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _departmentService = departmentService;
        _notificationService = notificationService;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new() { Date = DateTime.Today.AddDays(1) };

    public List<EmployeeDto> Employees { get; set; } = new();
    public List<EmployeeDto> Engineers { get; set; } = new();
    public List<DepartmentDto> Departments { get; set; } = new();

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
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var allEmployees = (await _employeeService.GetAllAsync()).ToList();
        var selected = allEmployees.Where(e => Input.EmployeeIds.Contains(e.Id)).ToList();

        if (Input.DepartmentIds.Any())
        {
            selected.AddRange(allEmployees.Where(e => Input.DepartmentIds.Contains(e.DepartmentId)));
            selected = selected.GroupBy(x => x.Id).Select(g => g.First()).ToList();
        }

        if (!selected.Any())
        {
            await OnGetAsync();
            return Page();
        }

        if (Input.PrioritizeByExpiry)
        {
            var allAtt = (await _attestationService.GetAllAsync()).ToList();
            selected = selected
                .OrderBy(e => allAtt
                    .Where(a => a.EmployeeId == e.Id && a.Status == AttestationStatus.Passed)
                    .OrderByDescending(a => a.Date)
                    .Select(a => a.Date.AddYears(1))
                    .FirstOrDefault(DateTime.MinValue))
                .ToList();
        }

        foreach (var employee in selected)
        {
            var dto = new AttestationDto
            {
                EmployeeId = employee.Id,
                ResponsibleEngineerId = Input.ResponsibleEngineerId,
                Date = Input.Date,
                Status = AttestationStatus.InProgress
            };
            await _attestationService.CreateAsync(dto);

            var identityUser = await FindIdentityUserSafeAsync(employee.Email)
                ?? await _userManager.FindByNameAsync(employee.Email);
            var targetEmail = identityUser?.Email ?? employee.Email;

            await _notificationService.SendAsync(targetEmail, "Назначена аттестация",
                $"Вам назначена аттестация на {Input.Date:dd.MM.yyyy}. Подготовьтесь к тестированию.");

            if (Input.ResponsibleEngineerId.HasValue)
            {
                var responsible = allEmployees.FirstOrDefault(x => x.Id == Input.ResponsibleEngineerId.Value);
                if (responsible is not null && !string.IsNullOrWhiteSpace(responsible.Email))
                {
                    await _notificationService.SendAsync(responsible.Email,
                        "Назначены ответственным за аттестацию",
                        $"Вы назначены ответственным за аттестацию сотрудника {employee.FirstName} {employee.LastName} на {Input.Date:dd.MM.yyyy}.");
                }
            }
        }

        return RedirectToPage("/Attestations/Index");
    }

    private async Task<ApplicationUser?> FindIdentityUserSafeAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var normalized = _userManager.NormalizeEmail(email);
        return await _userManager.Users
            .Where(u => u.NormalizedEmail == normalized)
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync();
    }
}
