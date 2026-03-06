using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditAttestationModel : PageModel
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;

    public EditAttestationModel(IAttestationService attestationService, IEmployeeService employeeService)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
    }

    [BindProperty]
    public EditInput Input { get; set; } = new();

    public List<EmployeeDto> Employees { get; set; } = new();
    public List<EmployeeDto> Engineers { get; set; } = new();

    public class EditInput
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public Guid? ResponsibleEngineerId { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = "InProgress";
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var dto = await _attestationService.GetByIdAsync(id);
        if (dto is null) return RedirectToPage("/Attestations/Index");

        var all = (await _employeeService.GetAllAsync()).ToList();
        Employees = all;
        Engineers = all.Where(x => x.Role == Role.SafetyEngineer || x.Role == Role.Administrator).ToList();

        Input = new EditInput
        {
            Id = dto.Id,
            EmployeeId = dto.EmployeeId,
            ResponsibleEngineerId = dto.ResponsibleEngineerId,
            Date = dto.Date,
            Status = dto.Status.ToString()
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var dto = new AttestationDto
        {
            Id = Input.Id,
            EmployeeId = Input.EmployeeId,
            ResponsibleEngineerId = Input.ResponsibleEngineerId,
            Date = Input.Date,
            Status = Enum.Parse<AttestationStatus>(Input.Status)
        };

        await _attestationService.UpdateAsync(dto);
        return RedirectToPage("/Attestations/Index");
    }
}
