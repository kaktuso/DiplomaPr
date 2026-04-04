using System.Collections.Concurrent;

namespace Diploma1.Web.Middleware;

/// <summary>
/// Middleware для ограничения частоты запросов (Rate Limiting).
/// Защищает от брутфорс-атак и избыточных запросов.
/// </summary>
public sealed class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly RateLimitingOptions _options;
    private readonly ConcurrentDictionary<string, ClientRequestInfo> _clients = new();

    public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger, RateLimitingOptions? options = null)
    {
        _next = next;
        _logger = logger;
        _options = options ?? new RateLimitingOptions();
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var clientKey = GetClientKey(context);

        if (string.IsNullOrEmpty(clientKey))
        {
            await _next(context);
            return;
        }

        var now = DateTime.UtcNow;

        var info = _clients.AddOrUpdate(
            clientKey,
            _ => new ClientRequestInfo { FirstRequestTime = now, RequestCount = 1 },
            (_, existing) =>
            {
                if (now - existing.FirstRequestTime > _options.Window)
                {
                    existing.FirstRequestTime = now;
                    existing.RequestCount = 1;
                }
                else
                {
                    existing.RequestCount++;
                }
                return existing;
            });

        if (info.RequestCount > _options.MaxRequests)
        {
            _logger.LogWarning("Rate limit превышен для клиента {ClientKey}: {Count} запросов за {Window}",
                clientKey, info.RequestCount, _options.Window);

            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers.RetryAfter = ((int)_options.Window.TotalSeconds).ToString();
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Слишком много запросов. Попробуйте позже.");
            return;
        }

        // Очистка устаревших записей (раз в 100 запросов)
        if (info.RequestCount == 1 && _clients.Count > 1000)
        {
            CleanupExpiredEntries(now);
        }

        await _next(context);
    }

    private static string GetClientKey(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "";
        var path = context.Request.Path.Value ?? "";

        // Для страниц авторизации — ограничение строже (по IP + path)
        if (path.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/Account/Register", StringComparison.OrdinalIgnoreCase))
        {
            return $"auth:{ip}:{path}";
        }

        return $"general:{ip}";
    }

    private void CleanupExpiredEntries(DateTime now)
    {
        var expiredKeys = _clients
            .Where(kvp => now - kvp.Value.FirstRequestTime > _options.Window * 2)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _clients.TryRemove(key, out _);
        }
    }
}

/// <summary>
/// Настройки Rate Limiting.
/// </summary>
public sealed class RateLimitingOptions
{
    /// <summary>
    /// Временное окно для подсчёта запросов.
    /// </summary>
    public TimeSpan Window { get; set; } = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Максимальное количество запросов в окне.
    /// </summary>
    public int MaxRequests { get; set; } = 120;
}

/// <summary>
/// Информация о запросах клиента.
/// </summary>
internal sealed class ClientRequestInfo
{
    public DateTime FirstRequestTime { get; set; }
    public int RequestCount { get; set; }
}

/// <summary>
/// Расширения для регистрации RateLimitingMiddleware в pipeline.
/// </summary>
public static class RateLimitingMiddlewareExtensions
{
    public static IApplicationBuilder UseRateLimiting(this IApplicationBuilder app, Action<RateLimitingOptions>? configure = null)
    {
        var options = new RateLimitingOptions();
        configure?.Invoke(options);
        return app.UseMiddleware<RateLimitingMiddleware>(options);
    }
}
