using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class RegisterModel : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();
    public string ErrorMessage { get; set; } = "";

    public class InputModel
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        // Пример: регистрация не реализована, только админ
        ErrorMessage = "Регистрация временно недоступна. Используйте аккаунт администратора.";
        return Page();
    }
}
