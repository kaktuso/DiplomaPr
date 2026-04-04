using Diploma1.Application.Audit;
using Diploma1.Application.Events;
using Diploma1.Application.Interfaces;
using Diploma1.Application.UseCases;
using Diploma1.Infrastructure;
using Diploma1.Infrastructure.Audit;
using Diploma1.Infrastructure.Data;
using Diploma1.Infrastructure.Events;
using Diploma1.Infrastructure.Events.Handlers;
using Diploma1.Infrastructure.Identity;
using Diploma1.Infrastructure.Persistence;
using Diploma1.Infrastructure.Stores;
using Diploma1.Web.Authorization;
using Diploma1.Web.Filters;
using Diploma1.Web.HealthChecks;
using Diploma1.Web.Hubs;
using Diploma1.Web.Middleware;
using Diploma1.Web.Services;
using Hangfire;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var allowLanAccess = builder.Configuration.GetValue<bool>("Networking:AllowLanAccess");
var lanPort = builder.Configuration.GetValue<int?>("Networking:Port") ?? 5171;
var lanHttpsPort = builder.Configuration.GetValue<int?>("Networking:HttpsPort") ?? 7248;
if (allowLanAccess)
{
    builder.WebHost.UseUrls(
        $"http://0.0.0.0:{lanPort}",
        $"http://localhost:{lanPort}",
        $"https://0.0.0.0:{lanHttpsPort}",
        $"https://localhost:{lanHttpsPort}");
}

ValidateEmailSettings(builder.Configuration);

builder.Services.AddHttpClient("resend", c =>
{
    c.BaseAddress = new Uri("https://api.resend.com/");
    c.DefaultRequestHeaders.Add("Authorization",
        $"Bearer {builder.Configuration["EmailSettings:ResendApiKey"]}");
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Hangfire
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHangfireServer();

// Регистрация Infrastructure сервисов (вместо HttpClient)
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection") ?? "");

// Регистрация AutoMapper вручную
var mapperConfig = new AutoMapper.MapperConfiguration(cfg =>
{
    cfg.AddMaps(typeof(Diploma1.Application.Mappings.EmployeeProfile).Assembly);
});
builder.Services.AddSingleton(mapperConfig.CreateMapper());

builder.Services.AddScoped<GlobalExceptionFilter>();
builder.Services.AddRazorPages().AddMvcOptions(options =>
{
    options.Filters.AddService<GlobalExceptionFilter>();
});
builder.Services.AddSignalR();
builder.Services.AddSession();
builder.Services.AddSingleton<IDataChangeNotifier, SignalRDataChangeNotifier>();
builder.Services.AddScoped<IQuestionStoreService, QuestionStoreService>();
builder.Services.AddScoped<ITestResultStoreService, TestResultStoreService>();
builder.Services.AddScoped<IDocumentStoreService, DocumentStoreService>();
builder.Services.AddScoped<IBriefingStoreService, BriefingStoreService>();
builder.Services.AddScoped<ICertificateStoreService, CertificateStoreService>();
builder.Services.AddScoped<IMedicalCommissionStoreService, MedicalCommissionStoreService>();
builder.Services.AddScoped<IPpeInventoryStoreService, PpeInventoryStoreService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<INotificationGateway, NotificationService>();
builder.Services.AddSingleton<IAccidentCounterService, AccidentCounterService>();
builder.Services.AddScoped<NotificationSchedulerJob>();
builder.Services.AddScoped<DashboardMetricsService>();
builder.Services.AddScoped<AutomaticReportsJob>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<IMedicalCommissionUseCaseService, MedicalCommissionUseCaseService>();
builder.Services.AddScoped<IPpeInventoryUseCaseService, PpeInventoryUseCaseService>();
builder.Services.AddScoped<IBriefingUseCaseService, BriefingUseCaseService>();
builder.Services.AddScoped<ICertificateUseCaseService, CertificateUseCaseService>();
builder.Services.AddScoped<IDocumentUseCaseService, DocumentUseCaseService>();
builder.Services.AddScoped<ITestAttestationUseCaseService, TestAttestationUseCaseService>();
builder.Services.AddScoped<IQuestionUseCaseService, QuestionUseCaseService>();
builder.Services.AddScoped<IAttestationUseCaseService, AttestationUseCaseService>();
builder.Services.AddScoped<IAttestationEditUseCaseService, AttestationEditUseCaseService>();
builder.Services.AddScoped<IMonitoringUseCaseService, MonitoringUseCaseService>();
builder.Services.AddScoped<IMonitoringQueryUseCaseService, MonitoringQueryUseCaseService>();
builder.Services.AddScoped<IAttestationQueryUseCaseService, AttestationQueryUseCaseService>();
builder.Services.AddHostedService<DashboardBroadcastService>();

// Audit
builder.Services.AddSingleton<IAuditService, InMemoryAuditService>();
builder.Services.AddScoped<AuditLogUseCaseService>();

// Analytics & Export
builder.Services.AddScoped<AnalyticsService>();
builder.Services.AddScoped<AnalyticsExportService>();

// Domain Event Dispatcher & Handlers
builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
builder.Services.AddScoped<IDomainEventHandler<Diploma1.Domain.Events.EmployeeCreatedEvent>, EmployeeCreatedAuditHandler>();
builder.Services.AddScoped<IDomainEventHandler<Diploma1.Domain.Events.AttestationStatusChangedEvent>, AttestationStatusChangedAuditHandler>();
builder.Services.AddScoped<IDomainEventHandler<Diploma1.Domain.Events.BriefingCompletedEvent>, BriefingCompletedAuditHandler>();
builder.Services.AddScoped<IDomainEventHandler<Diploma1.Domain.Events.WorkplaceViolationDetectedEvent>, WorkplaceViolationAuditHandler>();

// Health Checks
builder.Services.AddApplicationHealthChecks();
builder.Services.AddHttpContextAccessor();

// Authorization policies & handlers
builder.Services.AddCustomAuthorizationHandlers();
builder.Services.AddAuthorization(options => options.AddCustomPolicies());

var app = builder.Build();

// Seed данных
await SeedData.InitializeAsync(app.Services);

app.UseExceptionHandler("/Error");
app.UseStatusCodePagesWithReExecute("/Error", "?statusCode={0}");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseForwardedHeaders();
if (!allowLanAccess)
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRateLimiting(opts =>
{
    opts.MaxRequests = 120;
    opts.Window = TimeSpan.FromMinutes(1);
});
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseAuditMiddleware();
app.UseAntiforgery();

app.MapHealthChecks("/healthz");

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new[] { new HangfireDashboardAuthorizationFilter() }
});

app.MapRazorPages();
app.MapHub<DashboardHub>("/hubs/dashboard");

app.MapGet("/api/dashboard/summary", async (DashboardMetricsService metrics) =>
{
    return Results.Ok(await metrics.BuildAsync());
}).RequireAuthorization();

// Настройка фоновых задач
BackgroundJobManager.SendAttestationReminders();
BackgroundJobManager.SendTestRetakeNotifications();
RecurringJob.AddOrUpdate<NotificationSchedulerJob>("send-expiry-notifications", j => j.SendExpiryNotificationsAsync(), Cron.Daily);
RecurringJob.AddOrUpdate<AutomaticReportsJob>("generate-daily-reports", j => j.GenerateDailyReportsAsync(), Cron.Daily);

app.Run();

static void ValidateEmailSettings(IConfiguration configuration)
{
    var resendKey = configuration["EmailSettings:ResendApiKey"];
    var hasResend = !string.IsNullOrWhiteSpace(resendKey) &&
                    !resendKey.Contains("re_YOUR", StringComparison.OrdinalIgnoreCase);

    var username = configuration["EmailSettings:Username"];
    var password = configuration["EmailSettings:Password"];
    var hasSmtp = !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password) &&
                  !username.Contains("your-email", StringComparison.OrdinalIgnoreCase) &&
                  !password.Contains("your-app-password", StringComparison.OrdinalIgnoreCase);

    if (!hasResend && !hasSmtp)
    {
        Console.WriteLine("[WARN] Email не настроен. Добавьте EmailSettings:ResendApiKey (рекомендуется) в appsettings.json.");
    }
}

public static class BackgroundJobManager
{
    public static void SendAttestationReminders()
    {
        RecurringJob.AddOrUpdate("send-attestation-reminders", () => Console.WriteLine($"[{DateTime.Now}] Отправка напоминаний об аттестациях"), Cron.Daily);
    }

    public static void SendTestRetakeNotifications()
    {
        RecurringJob.AddOrUpdate("send-test-retake-notifications", () => Console.WriteLine($"[{DateTime.Now}] Отправка уведомлений о пересдаче"), Cron.Daily);
    }
}

public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return httpContext.User.IsInRole("Administrator") || httpContext.User.IsInRole("SafetyEngineer");
    }
}
