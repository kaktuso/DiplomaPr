using Hangfire;
using MailKit.Security;
using MimeKit;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Diploma1.Application.Interfaces;

namespace Diploma1.Web.Services;

public class NotificationService : INotificationGateway
{
    private readonly IConfiguration _configuration;
    private readonly IBackgroundJobClient _backgroundJobs;
    private readonly ILogger<NotificationService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public NotificationService(
        IConfiguration configuration,
        IBackgroundJobClient backgroundJobs,
        ILogger<NotificationService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _configuration = configuration;
        _backgroundJobs = backgroundJobs;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task SendAsync(string to, string subject, string body)
    {
        if (!IsDeliverableAddress(to))
        {
            _logger.LogInformation("Email пропущен: тестовый адрес {Recipient}", to);
            return;
        }
        _backgroundJobs.Enqueue<NotificationService>(s => s.ProcessEmailAsync(to, subject, body));
        await Task.CompletedTask;
    }

    public async Task SendBulkAsync(IEnumerable<string> recipients, string subject, string body)
    {
        foreach (var r in recipients.Where(x => !string.IsNullOrWhiteSpace(x)).Distinct())
            await SendAsync(r, subject, body);
    }

    [AutomaticRetry(Attempts = 5, DelaysInSeconds = new[] { 60, 120, 300, 600, 1200 })]
    public async Task ProcessEmailAsync(string to, string subject, string body)
    {
        if (!IsDeliverableAddress(to)) return;

        // 1. Resend API (HTTPS/443 — работает при любом блоке SMTP-портов)
        var resendKey = _configuration["EmailSettings:ResendApiKey"];
        if (!string.IsNullOrWhiteSpace(resendKey) &&
            !resendKey.Contains("re_YOUR", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                await SendViaResendAsync(to, subject, body, resendKey);
                return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Resend: ошибка отправки на {Recipient}. Fallback → SMTP.", to);
            }
        }

        // 2. Fallback: SMTP
        var smtpOk = await SendViaSmtpAsync(to, subject, body);
        if (!smtpOk)
        {
            _logger.LogError("Email не доставлен на {Recipient}. Для гарантированной доставки настройте EmailSettings:ResendApiKey (HTTPS/443).", to);
        }
    }

    // ──────────────────────────────────────────────────────────
    // Resend.com REST API  (port 443, не блокируется ISP)
    // ──────────────────────────────────────────────────────────
    private async Task SendViaResendAsync(string to, string subject, string body, string apiKey)
    {
        var from   = _configuration["EmailSettings:SenderEmail"]
                  ?? _configuration["EmailSettings:Username"]
                  ?? throw new InvalidOperationException("SenderEmail не задан.");
        var senderName = _configuration["EmailSettings:SenderName"] ?? "Система охраны труда";

        using var client = _httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var payload = new
        {
            from    = $"{senderName} <{from}>",
            to      = new[] { to },
            subject = subject,
            html    = body
        };

        var json = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var response = await client.PostAsync("https://api.resend.com/emails", json);

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"Resend вернул {(int)response.StatusCode}: {err}");
        }

        _logger.LogInformation("Email отправлен через Resend на {Recipient}. Тема: {Subject}", to, subject);
    }

    // ──────────────────────────────────────────────────────────
    // SMTP fallback через MailKit (с IPv4-форсингом)
    // ──────────────────────────────────────────────────────────
    private async Task<bool> SendViaSmtpAsync(string to, string subject, string body)
    {
        var username   = _configuration["EmailSettings:Username"];
        var password   = _configuration["EmailSettings:Password"];
        var senderName = _configuration["EmailSettings:SenderName"] ?? "Система охраны труда";

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
            username.Contains("your-email", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("SMTP не настроен — пропускаем отправку на {Recipient}.", to);
            return false;
        }

        var plans = BuildSmtpPlans(username).ToList();
        Exception? lastEx = null;

        foreach (var plan in plans)
        {
            try
            {
                // Форсируем IPv4, чтобы обойти WSAENETUNREACH (10051) при отключённом IPv6
                var connectHost = await ResolveToIpv4Async(plan.Host);

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(senderName, username));
                message.To.Add(MailboxAddress.Parse(to));
                message.Subject = subject;
                message.Body = new BodyBuilder { HtmlBody = body }.ToMessageBody();

                using var client = new MailKit.Net.Smtp.SmtpClient();
                client.Timeout = 20_000;
                client.ServerCertificateValidationCallback = (_, _, _, _) => true;

                _logger.LogInformation("SMTP попытка: {Host}({Ip}):{Port}", plan.Host, connectHost, plan.Port);

                await client.ConnectAsync(connectHost, plan.Port, plan.Security);
                await client.AuthenticateAsync(username, password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation("Email отправлен через SMTP на {Recipient}.", to);
                return true;
            }
            catch (Exception ex)
            {
                lastEx = ex;
                _logger.LogWarning(ex, "SMTP неудача: {Host}:{Port}", plan.Host, plan.Port);
            }
        }

        _logger.LogError(lastEx, "Email не отправлен на {Recipient} ни через один SMTP план.", to);
        return false;
    }

    private static async Task<string> ResolveToIpv4Async(string host)
    {
        try
        {
            var ips  = await Dns.GetHostAddressesAsync(host);
            var ipv4 = ips.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
            return ipv4?.ToString() ?? host;
        }
        catch { return host; }
    }

    private static IEnumerable<(string Host, int Port, SecureSocketOptions Security)> BuildSmtpPlans(string username)
    {
        var domain = ExtractDomain(username) ?? "";

        (string host, int port, SecureSocketOptions sec) primary = domain switch
        {
            "mail.ru" or "bk.ru" or "inbox.ru" or "list.ru"
                => ("smtp.mail.ru", 465, SecureSocketOptions.SslOnConnect),
            "gmail.com"
                => ("smtp.gmail.com", 587, SecureSocketOptions.StartTlsWhenAvailable),
            "yandex.ru" or "ya.ru"
                => ("smtp.yandex.ru", 465, SecureSocketOptions.SslOnConnect),
            "outlook.com" or "hotmail.com" or "live.com"
                => ("smtp.office365.com", 587, SecureSocketOptions.StartTlsWhenAvailable),
            _ => ("smtp." + domain, 587, SecureSocketOptions.StartTlsWhenAvailable)
        };

        yield return (primary.host, primary.port, primary.sec);
        // Альтернативный порт того же хоста
        yield return primary.port == 465
            ? (primary.host, 587,  SecureSocketOptions.StartTlsWhenAvailable)
            : (primary.host, 465,  SecureSocketOptions.SslOnConnect);
        yield return (primary.host, 2525, SecureSocketOptions.StartTlsWhenAvailable);
    }

    private static string? ExtractDomain(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) return null;
        return email.Split('@').Last().Trim().ToLowerInvariant();
    }

    private static bool IsDeliverableAddress(string? email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@')) return false;
        var domain = email.Split('@').Last().Trim().ToLowerInvariant();
        return domain is not ("example.com" or "localhost" or "test.local");
    }
}
