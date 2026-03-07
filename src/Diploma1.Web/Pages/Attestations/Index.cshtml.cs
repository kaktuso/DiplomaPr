using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;

public class AttestationsIndexModel : PageModel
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

    public async Task OnGetAsync()
    {
        Attestations = (await _queryUseCase.GetAttestationsAsync(StatusFilter)).ToList();
        LatestResults = (await _queryUseCase.GetLatestResultsAsync()).ToList();
    }

    public async Task<IActionResult> OnPostCompleteAsync(Guid id)
    {
        var result = await _useCase.CompleteAsync(id);
        if (!result.IsSuccess)
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось завершить аттестацию.");

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCancelAsync(Guid id)
    {
        var result = await _useCase.CancelAsync(id);
        if (!result.IsSuccess)
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось отменить аттестацию.");

        return RedirectToPage();
    }
}
