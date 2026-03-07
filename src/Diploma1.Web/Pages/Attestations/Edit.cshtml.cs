using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditAttestationModel : PageModel
{
    private readonly IAttestationEditUseCaseService _useCase;

    public EditAttestationModel(IAttestationEditUseCaseService useCase)
    {
        _useCase = useCase;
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
        var result = await _useCase.GetEditDataAsync(id);
        if (!result.IsSuccess || result.Value is null)
            return RedirectToPage("/Attestations/Index");

        var data = result.Value;
        Employees = data.Employees;
        Engineers = data.Engineers;

        Input = new EditInput
        {
            Id = data.Attestation.Id,
            EmployeeId = data.Attestation.EmployeeId,
            ResponsibleEngineerId = data.Attestation.ResponsibleEngineerId,
            Date = data.Attestation.Date,
            Status = data.Attestation.Status.ToString()
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = await _useCase.UpdateAsync(Input.Id, Input.EmployeeId, Input.ResponsibleEngineerId, Input.Date, Input.Status);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось обновить аттестацию.");
            return Page();
        }

        return RedirectToPage("/Attestations/Index");
    }
}
