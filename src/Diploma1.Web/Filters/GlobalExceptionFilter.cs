using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Diploma1.Web.Filters;

public class GlobalExceptionFilter : IAsyncExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public Task OnExceptionAsync(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Unhandled UI exception at {Path}", context.HttpContext.Request.Path);

        var message = context.Exception switch
        {
            ArgumentException => "Переданы некорректные параметры. Проверьте заполнение формы.",
            InvalidOperationException => "Операция недоступна в текущем состоянии данных.",
            Microsoft.EntityFrameworkCore.DbUpdateException => "Ошибка сохранения данных. Проверьте введённые значения и повторите попытку.",
            _ => "Произошла непредвиденная ошибка. Попробуйте ещё раз или обратитесь к администратору."
        };

        context.ExceptionHandled = true;
        context.Result = new RedirectToPageResult("/Error", new { message });
        return Task.CompletedTask;
    }
}
