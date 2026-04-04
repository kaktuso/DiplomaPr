using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;

public class AttestationsIndexModel : PagedPageModel
{
    private readonly IAttestationQueryUseCaseService _queryUseCase;
    private readonly IAttestationUseCaseService _useCase;

    public AttestationsIndexModel(
        IAttestationQueryUseCaseService queryUseCase,
        IAttestationUseCaseService useCase)
    {
        _queryUseCase = queryUseCase;
        _useCase = useCase;
    }

    public List<Diploma1.Application.DTO.AttestationIndexRowDto> Attestations { get; set; } = new();
    public List<Diploma1.Application.DTO.AttestationResultRowDto> LatestResults { get; set; } = new();
    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    private const int PageSize = 10;

    public async Task OnGetAsync()
    {
        var effectiveFilter = string.IsNullOrWhiteSpace(StatusFilter) ? "InProgress" : StatusFilter;
        var att = (await _queryUseCase.GetAttestationsAsync(effectiveFilter))
            .Where(x => string.IsNullOrWhiteSpace(Search)
                        || x.EmployeeFullName.Contains(Search, StringComparison.OrdinalIgnoreCase)
                        || x.ResponsibleEngineerFullName.Contains(Search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Attestations = ApplyPaging(att, PageSize);

        LatestResults = (await _queryUseCase.GetLatestResultsAsync()).ToList();
    }

    public async Task<IActionResult> OnPostCancelAsync(Guid id)
    {
        var result = await _useCase.CancelAsync(id);
        if (!result.IsSuccess)
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось отменить аттестацию.");

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAssignRetakeAsync(Guid employeeId)
    {
        var result = await _useCase.AssignAsync(
            new List<Guid> { employeeId },
            new List<Guid>(),
            null,
            DateTime.Today,
            false);

        if (!result.IsSuccess)
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось назначить пересдачу.");

        return RedirectToPage();
    }
}
