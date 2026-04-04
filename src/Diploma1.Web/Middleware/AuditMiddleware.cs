using Diploma1.Application.Audit;
using System.Diagnostics;
using System.Security.Claims;

namespace Diploma1.Web.Middleware;

/// <summary>
/// Middleware для автоматического аудита HTTP-запросов.
/// Записывает действия пользователей на основе HTTP-методов и маршрутов.
/// </summary>
public sealed class AuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditMiddleware> _logger;

    /// <summary>
    /// Маршруты, которые не отслеживаются (статика, SignalR, healthcheck).
    /// </summary>
    private static readonly string[] ExcludedPrefixes =
    [
        "/css", "/js", "/lib", "/images", "/favicon",
        "/hubs/", "/_framework", "/healthz", "/api/dashboard"
    ];

    /// <summary>
    /// Маппинг путей страниц к категориям аудита.
    /// </summary>
    private static readonly Dictionary<string, AuditEntityCategory> PathCategoryMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/Employees"] = AuditEntityCategory.Employee,
        ["/Attestations"] = AuditEntityCategory.Attestation,
        ["/Briefings"] = AuditEntityCategory.Briefing,
        ["/MedicalCommissions"] = AuditEntityCategory.MedicalCommission,
        ["/PpeInventory"] = AuditEntityCategory.PpeInventory,
        ["/Certificates"] = AuditEntityCategory.Certificate,
        ["/Documents"] = AuditEntityCategory.Document,
        ["/Tests"] = AuditEntityCategory.TestResult,
        ["/Monitoring"] = AuditEntityCategory.Monitoring
    };

    public AuditMiddleware(RequestDelegate next, ILogger<AuditMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IAuditService auditService)
    {
        var path = context.Request.Path.Value ?? "";

        // Пропускаем статику и служебные маршруты
        if (IsExcluded(path))
        {
            await _next(context);
            return;
        }

        var sw = Stopwatch.StartNew();

        await _next(context);

        sw.Stop();

        // Логируем только POST-запросы (мутации) от аутентифицированных пользователей
        if (context.Request.Method == HttpMethods.Post &&
            context.User.Identity?.IsAuthenticated == true &&
            context.Response.StatusCode < 400)
        {
            try
            {
                var userEmail = context.User.FindFirstValue(ClaimTypes.Email) ?? "unknown";
                var userName = context.User.FindFirstValue(ClaimTypes.Name) ??
                               context.User.Identity?.Name ?? "unknown";
                var action = ResolveAction(path);
                var category = ResolveCategory(path);

                auditService.Log(new AuditEntry
                {
                    Id = Guid.NewGuid(),
                    Timestamp = DateTime.UtcNow,
                    UserEmail = userEmail,
                    UserName = userName,
                    Action = action,
                    EntityCategory = category,
                    Description = $"{context.Request.Method} {path} — {context.Response.StatusCode} ({sw.ElapsedMilliseconds}ms)",
                    IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                    UserAgent = context.Request.Headers.UserAgent.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Ошибка записи аудита для {Path}", path);
            }
        }
    }

    private static bool IsExcluded(string path)
    {
        foreach (var prefix in ExcludedPrefixes)
        {
            if (path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private static AuditActionType ResolveAction(string path)
    {
        if (path.Contains("Create", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("Assign", StringComparison.OrdinalIgnoreCase))
            return AuditActionType.Create;

        if (path.Contains("Edit", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("Update", StringComparison.OrdinalIgnoreCase))
            return AuditActionType.Update;

        if (path.Contains("Delete", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("Remove", StringComparison.OrdinalIgnoreCase))
            return AuditActionType.Delete;

        if (path.Contains("Export", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("Report", StringComparison.OrdinalIgnoreCase))
            return AuditActionType.Export;

        if (path.Contains("Login", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("Register", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("Logout", StringComparison.OrdinalIgnoreCase))
            return AuditActionType.Authentication;

        if (path.Contains("Complete", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("Confirm", StringComparison.OrdinalIgnoreCase))
            return AuditActionType.Complete;

        return AuditActionType.Update;
    }

    private static AuditEntityCategory ResolveCategory(string path)
    {
        foreach (var kvp in PathCategoryMap)
        {
            if (path.Contains(kvp.Key, StringComparison.OrdinalIgnoreCase))
                return kvp.Value;
        }
        return AuditEntityCategory.Employee;
    }
}

/// <summary>
/// Расширения для регистрации AuditMiddleware в pipeline.
/// </summary>
public static class AuditMiddlewareExtensions
{
    public static IApplicationBuilder UseAuditMiddleware(this IApplicationBuilder app)
    {
        return app.UseMiddleware<AuditMiddleware>();
    }
}
