using Diploma1.Web.Models;
using Diploma1.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditQuestionModel : PageModel
{
    private readonly QuestionStoreService _questionStore;
    public EditQuestionModel(QuestionStoreService questionStore) => _questionStore = questionStore;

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
        var q = _questionStore.Get(id);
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
        _questionStore.Update(new QuestionDto
        {
            Id = Input.Id,
            Text = Input.Text,
            CorrectAnswer = Input.CorrectAnswer,
            Option1 = Input.Option1,
            Option2 = Input.Option2,
            Option3 = Input.Option3,
            Option4 = Input.Option4
        });

        return RedirectToPage("/Tests/ManageQuestions");
    }
}
