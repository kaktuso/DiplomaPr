using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;

namespace Diploma1.Web.Services;

/// <summary>
/// Сервис аналитики — расширенные метрики и статистика по охране труда.
/// </summary>
public sealed class AnalyticsService
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IAttestationService _attestationService;
    private readonly IMonitoringService _monitoringService;
    private readonly IBriefingStoreService _briefingStore;
    private readonly ICertificateStoreService _certificateStore;
    private readonly IMedicalCommissionStoreService _medicalStore;
    private readonly IPpeInventoryStoreService _ppeStore;

    public AnalyticsService(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        IAttestationService attestationService,
        IMonitoringService monitoringService,
        IBriefingStoreService briefingStore,
        ICertificateStoreService certificateStore,
        IMedicalCommissionStoreService medicalStore,
        IPpeInventoryStoreService ppeStore)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _attestationService = attestationService;
        _monitoringService = monitoringService;
        _briefingStore = briefingStore;
        _certificateStore = certificateStore;
        _medicalStore = medicalStore;
        _ppeStore = ppeStore;
    }

    /// <summary>
    /// Собирает полную аналитическую сводку.
    /// </summary>
    public async Task<AnalyticsSummary> BuildFullSummaryAsync()
    {
        var employees = (await _employeeService.GetAllAsync()).ToList();
        var departments = (await _departmentService.GetAllAsync()).ToList();
        var attestations = (await _attestationService.GetAllAsync()).ToList();
        var monitoring = (await _monitoringService.GetAllAsync()).ToList();
        var briefings = _briefingStore.GetAll().ToList();
        var certificates = _certificateStore.GetAll().ToList();
        var medicals = _medicalStore.GetAll().ToList();
        var ppeItems = _ppeStore.GetAll().ToList();

        var summary = new AnalyticsSummary
        {
            GeneratedAt = DateTime.UtcNow,

            // Общие показатели
            TotalEmployees = employees.Count,
            TotalDepartments = departments.Count,

            // Статистика по ролям
            RoleDistribution = employees
                .GroupBy(e => e.Role)
                .ToDictionary(g => g.Key.ToString(), g => g.Count()),

            // Сотрудники по отделам
            EmployeesByDepartment = employees
                .GroupBy(e => e.DepartmentId)
                .ToDictionary(
                    g => departments.FirstOrDefault(d => d.Id == g.Key)?.Name ?? g.Key.ToString(),
                    g => g.Count()),

            // Аттестации
            AttestationStats = new AttestationAnalytics
            {
                Total = attestations.Count,
                NotStarted = attestations.Count(a => a.Status == AttestationStatus.NotStarted),
                InProgress = attestations.Count(a => a.Status == AttestationStatus.InProgress),
                Passed = attestations.Count(a => a.Status == AttestationStatus.Passed),
                Failed = attestations.Count(a => a.Status == AttestationStatus.Failed),
                Expired = attestations.Count(a => a.Status == AttestationStatus.Expired),
                PassRate = attestations.Count > 0
                    ? Math.Round(100.0 * attestations.Count(a => a.Status == AttestationStatus.Passed) / attestations.Count, 1)
                    : 0,
                ByMonth = attestations
                    .Where(a => a.Date.Year == DateTime.Today.Year)
                    .GroupBy(a => a.Date.Month)
                    .OrderBy(g => g.Key)
                    .ToDictionary(g => GetMonthName(g.Key), g => g.Count())
            },

            // Мониторинг
            MonitoringStats = new MonitoringAnalytics
            {
                TotalRecords = monitoring.Count,
                Violations = monitoring.Count(m => m.IsViolation),
                ComplianceRate = monitoring.Count > 0
                    ? Math.Round(100.0 * monitoring.Count(m => !m.IsViolation) / monitoring.Count, 1)
                    : 100,
                ByMonth = monitoring
                    .Where(m => m.Date.Year == DateTime.Today.Year)
                    .GroupBy(m => m.Date.Month)
                    .OrderBy(g => g.Key)
                    .ToDictionary(g => GetMonthName(g.Key), g => g.Count()),
                ViolationsByMonth = monitoring
                    .Where(m => m.IsViolation && m.Date.Year == DateTime.Today.Year)
                    .GroupBy(m => m.Date.Month)
                    .OrderBy(g => g.Key)
                    .ToDictionary(g => GetMonthName(g.Key), g => g.Count())
            },

            // Инструктажи
            BriefingStats = new BriefingAnalytics
            {
                Total = briefings.Count,
                Completed = briefings.Count(b => b.IsCompleted),
                Pending = briefings.Count(b => !b.IsCompleted),
                CompletionRate = briefings.Count > 0
                    ? Math.Round(100.0 * briefings.Count(b => b.IsCompleted) / briefings.Count, 1)
                    : 0,
                ByType = briefings
                    .GroupBy(b => b.BriefingType)
                    .ToDictionary(g => g.Key, g => g.Count())
            },

            // Удостоверения
            CertificateStats = new CertificateAnalytics
            {
                Total = certificates.Count,
                Active = certificates.Count(c => c.ExpiryDate.HasValue && c.ExpiryDate.Value > DateTime.Today),
                Expired = certificates.Count(c => c.ExpiryDate.HasValue && c.ExpiryDate.Value <= DateTime.Today),
                ExpiringSoon = certificates.Count(c =>
                    c.ExpiryDate.HasValue &&
                    c.ExpiryDate.Value > DateTime.Today &&
                    c.ExpiryDate.Value <= DateTime.Today.AddDays(30))
            },

            // Медкомиссии
            MedicalStats = new MedicalAnalytics
            {
                Total = medicals.Count,
                Approved = medicals.Count(m => m.ConductedAt != null),
                Pending = medicals.Count(m => m.ConductedAt == null),
                ApprovalRate = medicals.Count > 0
                    ? Math.Round(100.0 * medicals.Count(m => m.ConductedAt != null) / medicals.Count, 1)
                    : 0
            },

            // СИЗ
            PpeStats = new PpeAnalytics
            {
                TotalItems = ppeItems.Count,
                IssuedItems = ppeItems.Count(p => p.IsCompleted),
                PendingItems = ppeItems.Count(p => !p.IsCompleted)
            }
        };

        return summary;
    }

    private static string GetMonthName(int month) => month switch
    {
        1 => "Январь",
        2 => "Февраль",
        3 => "Март",
        4 => "Апрель",
        5 => "Май",
        6 => "Июнь",
        7 => "Июль",
        8 => "Август",
        9 => "Сентябрь",
        10 => "Октябрь",
        11 => "Ноябрь",
        12 => "Декабрь",
        _ => $"Месяц {month}"
    };
}

/// <summary>
/// Полная аналитическая сводка по ОТ.
/// </summary>
public sealed class AnalyticsSummary
{
    public DateTime GeneratedAt { get; set; }
    public int TotalEmployees { get; set; }
    public int TotalDepartments { get; set; }
    public Dictionary<string, int> RoleDistribution { get; set; } = new();
    public Dictionary<string, int> EmployeesByDepartment { get; set; } = new();
    public AttestationAnalytics AttestationStats { get; set; } = new();
    public MonitoringAnalytics MonitoringStats { get; set; } = new();
    public BriefingAnalytics BriefingStats { get; set; } = new();
    public CertificateAnalytics CertificateStats { get; set; } = new();
    public MedicalAnalytics MedicalStats { get; set; } = new();
    public PpeAnalytics PpeStats { get; set; } = new();
}

public sealed class AttestationAnalytics
{
    public int Total { get; set; }
    public int NotStarted { get; set; }
    public int InProgress { get; set; }
    public int Passed { get; set; }
    public int Failed { get; set; }
    public int Expired { get; set; }
    public double PassRate { get; set; }
    public Dictionary<string, int> ByMonth { get; set; } = new();
}

public sealed class MonitoringAnalytics
{
    public int TotalRecords { get; set; }
    public int Violations { get; set; }
    public double ComplianceRate { get; set; }
    public Dictionary<string, int> ByMonth { get; set; } = new();
    public Dictionary<string, int> ViolationsByMonth { get; set; } = new();
}

public sealed class BriefingAnalytics
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public double CompletionRate { get; set; }
    public Dictionary<string, int> ByType { get; set; } = new();
}

public sealed class CertificateAnalytics
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Expired { get; set; }
    public int ExpiringSoon { get; set; }
}

public sealed class MedicalAnalytics
{
    public int Total { get; set; }
    public int Approved { get; set; }
    public int Pending { get; set; }
    public double ApprovalRate { get; set; }
}

public sealed class PpeAnalytics
{
    public int TotalItems { get; set; }
    public int IssuedItems { get; set; }
    public int PendingItems { get; set; }
}
