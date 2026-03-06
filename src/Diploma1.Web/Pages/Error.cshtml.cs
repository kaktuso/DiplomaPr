using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Diploma1.Web.Pages;

public class ErrorModel : PageModel
{
    private readonly ILogger<ErrorModel> _logger;

    public ErrorModel(ILogger<ErrorModel> logger)
    {
        _logger = logger;
    }

    public string Message { get; set; } = "Произошла ошибка при выполнении операции.";
    public int? StatusCode { get; set; }

    public void OnGet(int? statusCode = null, string? message = null)
    {
        StatusCode = statusCode;

        if (!string.IsNullOrWhiteSpace(message))
        {
            Message = message;
        }

        if (string.IsNullOrWhiteSpace(message) && statusCode is 403)
            Message = "Недостаточно прав для выполнения операции.";
        else if (string.IsNullOrWhiteSpace(message) && statusCode is 404)
            Message = "Запрошенная страница не найдена.";
        else if (string.IsNullOrWhiteSpace(message) && statusCode is >= 500)
            Message = "Ошибка сервера. Попробуйте позже.";

        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionFeature?.Error is not null)
        {
            _logger.LogError(exceptionFeature.Error, "Unhandled exception at path {Path}", exceptionFeature.Path);

            if (string.IsNullOrWhiteSpace(message) && exceptionFeature.Error is InvalidOperationException)
                Message = "Операция не может быть выполнена в текущем состоянии данных.";
            else if (string.IsNullOrWhiteSpace(message) && exceptionFeature.Error is Microsoft.EntityFrameworkCore.DbUpdateException)
                Message = "Ошибка сохранения данных. Проверьте корректность введенных значений.";
        }
    }
}
