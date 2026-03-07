using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

public class ManageQuestionsModel : PageModel
{
    private readonly IQuestionUseCaseService _useCase;
    public ManageQuestionsModel(IQuestionUseCaseService useCase) => _useCase = useCase;

    public List<QuestionDto> Questions { get; set; } = new();

    public Task OnGetAsync()
    {
        Questions = _useCase.GetQuestionsForManagement().ToList();
        return Task.CompletedTask;
    }

    public Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        _useCase.Delete(id);
        return Task.FromResult<IActionResult>(RedirectToPage());
    }
}
