using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Web.Models;
using Diploma1.Web.Services;

public class ManageQuestionsModel : PageModel
{
    private readonly QuestionStoreService _questionStore;
    public ManageQuestionsModel(QuestionStoreService questionStore) => _questionStore = questionStore;

    public List<QuestionDto> Questions { get; set; } = new();

    public Task OnGetAsync()
    {
        Questions = _questionStore.GetAll().OrderByDescending(x => x.CreatedAt).ToList();
        return Task.CompletedTask;
    }

    public Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        _questionStore.Delete(id);
        return Task.FromResult<IActionResult>(RedirectToPage());
    }
}
