using Diploma1.Application.Interfaces;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Diploma1.Web.HealthChecks;

/// <summary>
/// Health check для проверки подключения к базе данных.
/// </summary>
public sealed class DatabaseHealthCheck : IHealthCheck
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<DatabaseHealthCheck> _logger;

    public DatabaseHealthCheck(AppDbContext dbContext, ILogger<DatabaseHealthCheck> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);
            if (canConnect)
            {
                return HealthCheckResult.Healthy("Подключение к базе данных успешно.",
                    new Dictionary<string, object>
                    {
                        ["provider"] = _dbContext.Database.ProviderName ?? "unknown",
                        ["checkedAt"] = DateTime.UtcNow
                    });
            }

            return HealthCheckResult.Unhealthy("Не удалось подключиться к базе данных.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при проверке состояния базы данных");
            return HealthCheckResult.Unhealthy("Ошибка подключения к БД.", ex);
        }
    }
}

/// <summary>
/// Health check для проверки доступности store-сервисов (JSON-хранилищ).
/// </summary>
public sealed class StoreServicesHealthCheck : IHealthCheck
{
    private readonly IBriefingStoreService _briefingStore;
    private readonly ICertificateStoreService _certificateStore;
    private readonly IQuestionStoreService _questionStore;
    private readonly ILogger<StoreServicesHealthCheck> _logger;

    public StoreServicesHealthCheck(
        IBriefingStoreService briefingStore,
        ICertificateStoreService certificateStore,
        IQuestionStoreService questionStore,
        ILogger<StoreServicesHealthCheck> logger)
    {
        _briefingStore = briefingStore;
        _certificateStore = certificateStore;
        _questionStore = questionStore;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var errors = new List<string>();
        var data = new Dictionary<string, object>();

        try
        {
            var briefings = _briefingStore.GetAll();
            data["briefings"] = briefings.Count;
        }
        catch (Exception ex)
        {
            errors.Add($"BriefingStore: {ex.Message}");
            _logger.LogWarning(ex, "Ошибка BriefingStore");
        }

        try
        {
            var certs = _certificateStore.GetAll();
            data["certificates"] = certs.Count;
        }
        catch (Exception ex)
        {
            errors.Add($"CertificateStore: {ex.Message}");
            _logger.LogWarning(ex, "Ошибка CertificateStore");
        }

        try
        {
            var questions = _questionStore.GetAll();
            data["questions"] = questions.Count;
        }
        catch (Exception ex)
        {
            errors.Add($"QuestionStore: {ex.Message}");
            _logger.LogWarning(ex, "Ошибка QuestionStore");
        }

        data["checkedAt"] = DateTime.UtcNow;

        if (errors.Count > 0)
        {
            return HealthCheckResult.Degraded(
                $"Некоторые хранилища недоступны: {string.Join("; ", errors)}",
                data: data);
        }

        return HealthCheckResult.Healthy("Все хранилища доступны.", data);
    }
}

/// <summary>
/// Health check для проверки подсистемы уведомлений (email).
/// </summary>
public sealed class NotificationHealthCheck : IHealthCheck
{
    private readonly IConfiguration _configuration;

    public NotificationHealthCheck(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var data = new Dictionary<string, object> { ["checkedAt"] = DateTime.UtcNow };

        var resendKey = _configuration["EmailSettings:ResendApiKey"];
        var hasResend = !string.IsNullOrWhiteSpace(resendKey) &&
                        !resendKey.Contains("re_YOUR", StringComparison.OrdinalIgnoreCase);

        var smtpUser = _configuration["EmailSettings:Username"];
        var smtpPass = _configuration["EmailSettings:Password"];
        var hasSmtp = !string.IsNullOrWhiteSpace(smtpUser) &&
                      !smtpUser.Contains("your-email", StringComparison.OrdinalIgnoreCase) &&
                      !string.IsNullOrWhiteSpace(smtpPass) &&
                      !smtpPass.Contains("your-app-password", StringComparison.OrdinalIgnoreCase);

        data["resendConfigured"] = hasResend;
        data["smtpConfigured"] = hasSmtp;

        if (hasResend || hasSmtp)
        {
            var provider = hasResend ? "Resend API" : "SMTP";
            data["activeProvider"] = provider;
            return Task.FromResult(HealthCheckResult.Healthy(
                $"Email-уведомления настроены ({provider}).", data));
        }

        return Task.FromResult(HealthCheckResult.Degraded(
            "Email-уведомления не настроены. Уведомления не будут отправляться.", data: data));
    }
}

/// <summary>
/// Расширения для регистрации Health Checks.
/// </summary>
public static class HealthCheckExtensions
{
    public static IServiceCollection AddApplicationHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", tags: ["db", "critical"])
            .AddCheck<StoreServicesHealthCheck>("stores", tags: ["stores"])
            .AddCheck<NotificationHealthCheck>("notifications", tags: ["email"]);

        return services;
    }
}
