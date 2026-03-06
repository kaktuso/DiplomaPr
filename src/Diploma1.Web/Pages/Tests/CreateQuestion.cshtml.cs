using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Web.Models;
using Diploma1.Web.Services;

public class CreateQuestionModel : PageModel
{
    private readonly QuestionStoreService _questionStore;
    public CreateQuestionModel(QuestionStoreService questionStore) => _questionStore = questionStore;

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
        var dto = new QuestionDto
        {
            Id = Guid.NewGuid(),
            Text = Input.Text,
            CorrectAnswer = Input.CorrectAnswer,
            Option1 = Input.Option1,
            Option2 = Input.Option2,
            Option3 = Input.Option3,
            Option4 = Input.Option4,
            CreatedAt = DateTime.UtcNow
        };
        _questionStore.Add(dto);
        return RedirectToPage("/Tests/ManageQuestions");
    }
}
