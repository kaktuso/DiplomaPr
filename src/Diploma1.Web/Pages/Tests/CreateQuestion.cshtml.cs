using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;

public class CreateQuestionModel : PageModel
{
    private readonly IQuestionUseCaseService _useCase;
    public CreateQuestionModel(IQuestionUseCaseService useCase) => _useCase = useCase;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        public string Text { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";
        public string? Option1 { get; set; }
        public string? Option2 { get; set; }
        public string? Option3 { get; set; }
        public string? Option4 { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var result = _useCase.Create(Input.Text, Input.CorrectAnswer, Input.Option1, Input.Option2, Input.Option3, Input.Option4);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось создать вопрос.");
            return Page();
        }

        return RedirectToPage("/Tests/ManageQuestions");
    }
}
