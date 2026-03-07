using Diploma1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditQuestionModel : PageModel
{
    private readonly IQuestionUseCaseService _useCase;
    public EditQuestionModel(IQuestionUseCaseService useCase) => _useCase = useCase;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string CorrectAnswer { get; set; } = string.Empty;
        public string? Option1 { get; set; }
        public string? Option2 { get; set; }
        public string? Option3 { get; set; }
        public string? Option4 { get; set; }
    }

    public IActionResult OnGet(Guid id)
    {
        var q = _useCase.GetById(id);
        if (q is null) return RedirectToPage("/Tests/ManageQuestions");

        Input = new InputModel
        {
            Id = q.Id,
            Text = q.Text,
            CorrectAnswer = q.CorrectAnswer,
            Option1 = q.Option1,
            Option2 = q.Option2,
            Option3 = q.Option3,
            Option4 = q.Option4
        };

        return Page();
    }

    public IActionResult OnPost()
    {
        var result = _useCase.Update(Input.Id, Input.Text, Input.CorrectAnswer, Input.Option1, Input.Option2, Input.Option3, Input.Option4);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "Не удалось обновить вопрос.");
            return Page();
        }

        return RedirectToPage("/Tests/ManageQuestions");
    }
}
