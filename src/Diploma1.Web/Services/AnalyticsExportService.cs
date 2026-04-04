using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;

namespace Diploma1.Web.Services;

/// <summary>
/// Сервис генерации Excel-отчётов по аналитике и статистике ОТ.
/// Использует EPPlus для создания .xlsx файлов.
/// </summary>
public sealed class AnalyticsExportService
{
    private static bool _epplusInitialized;

    private static void EnsureEpplusLicense()
    {
        if (_epplusInitialized) return;
        ExcelPackage.License.SetNonCommercialPersonal("Diploma1");
        _epplusInitialized = true;
    }

    /// <summary>
    /// Генерирует комплексный Excel-отчёт по аналитической сводке.
    /// </summary>
    public byte[] GenerateAnalyticsReport(AnalyticsSummary summary)
    {
        EnsureEpplusLicense();

        using var package = new ExcelPackage();

        AddSummarySheet(package, summary);
        AddAttestationSheet(package, summary.AttestationStats);
        AddMonitoringSheet(package, summary.MonitoringStats);
        AddBriefingSheet(package, summary.BriefingStats);
        AddCertificateSheet(package, summary.CertificateStats);
        AddEmployeeDistributionSheet(package, summary);

        return package.GetAsByteArray();
    }

    private static void AddSummarySheet(ExcelPackage package, AnalyticsSummary summary)
    {
        var ws = package.Workbook.Worksheets.Add("Сводка");

        ws.Cells[1, 1].Value = "Аналитический отчёт по охране труда";
        ws.Cells[1, 1].Style.Font.Size = 16;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1, 1, 4].Merge = true;

        ws.Cells[2, 1].Value = $"Дата формирования: {summary.GeneratedAt.ToLocalTime():dd.MM.yyyy HH:mm}";
        ws.Cells[2, 1, 2, 4].Merge = true;

        var row = 4;
        AddHeaderRow(ws, row, "Показатель", "Значение");
        row++;

        var metrics = new Dictionary<string, object>
        {
            ["Всего сотрудников"] = summary.TotalEmployees,
            ["Всего отделов"] = summary.TotalDepartments,
            ["Аттестации — всего"] = summary.AttestationStats.Total,
            ["Аттестации — процент прохождения"] = $"{summary.AttestationStats.PassRate}%",
            ["Аттестации — в процессе"] = summary.AttestationStats.InProgress,
            ["Аттестации — пройдено"] = summary.AttestationStats.Passed,
            ["Аттестации — не пройдено"] = summary.AttestationStats.Failed,
            ["Аттестации — истекшие"] = summary.AttestationStats.Expired,
            ["Мониторинг — всего записей"] = summary.MonitoringStats.TotalRecords,
            ["Мониторинг — нарушения"] = summary.MonitoringStats.Violations,
            ["Мониторинг — соответствие нормам"] = $"{summary.MonitoringStats.ComplianceRate}%",
            ["Инструктажи — всего"] = summary.BriefingStats.Total,
            ["Инструктажи — завершено"] = summary.BriefingStats.Completed,
            ["Инструктажи — процент завершения"] = $"{summary.BriefingStats.CompletionRate}%",
            ["Удостоверения — всего"] = summary.CertificateStats.Total,
            ["Удостоверения — действующие"] = summary.CertificateStats.Active,
            ["Удостоверения — истекшие"] = summary.CertificateStats.Expired,
            ["Удостоверения — истекают в 30 дней"] = summary.CertificateStats.ExpiringSoon,
            ["Медкомиссии — всего"] = summary.MedicalStats.Total,
            ["Медкомиссии — одобрено"] = summary.MedicalStats.Approved,
            ["Медкомиссии — процент одобрения"] = $"{summary.MedicalStats.ApprovalRate}%",
            ["СИЗ — всего позиций"] = summary.PpeStats.TotalItems,
            ["СИЗ — выдано"] = summary.PpeStats.IssuedItems,
            ["СИЗ — ожидают выдачи"] = summary.PpeStats.PendingItems
        };

        foreach (var kvp in metrics)
        {
            ws.Cells[row, 1].Value = kvp.Key;
            ws.Cells[row, 2].Value = kvp.Value;
            row++;
        }

        ws.Column(1).Width = 45;
        ws.Column(2).Width = 20;
    }

    private static void AddAttestationSheet(ExcelPackage package, AttestationAnalytics stats)
    {
        var ws = package.Workbook.Worksheets.Add("Аттестации");

        ws.Cells[1, 1].Value = "Аттестации — детальная статистика";
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1, 1, 4].Merge = true;

        var row = 3;
        AddHeaderRow(ws, row, "Статус", "Количество", "Доля %");
        row++;

        var statusData = new (string Name, int Count, string Color)[]
        {
            ("Не начато", stats.NotStarted, "#6c757d"),
            ("В процессе", stats.InProgress, "#0d6efd"),
            ("Пройдено", stats.Passed, "#198754"),
            ("Не пройдено", stats.Failed, "#dc3545"),
            ("Истекшие", stats.Expired, "#ffc107")
        };

        foreach (var (name, count, _) in statusData)
        {
            ws.Cells[row, 1].Value = name;
            ws.Cells[row, 2].Value = count;
            ws.Cells[row, 3].Value = stats.Total > 0 ? Math.Round(100.0 * count / stats.Total, 1) : 0;
            ws.Cells[row, 3].Style.Numberformat.Format = "0.0";
            row++;
        }

        row += 2;
        ws.Cells[row, 1].Value = "По месяцам";
        ws.Cells[row, 1].Style.Font.Bold = true;
        row++;
        AddHeaderRow(ws, row, "Месяц", "Количество");
        row++;

        foreach (var m in stats.ByMonth)
        {
            ws.Cells[row, 1].Value = m.Key;
            ws.Cells[row, 2].Value = m.Value;
            row++;
        }

        ws.Column(1).Width = 25;
        ws.Column(2).Width = 15;
        ws.Column(3).Width = 15;
    }

    private static void AddMonitoringSheet(ExcelPackage package, MonitoringAnalytics stats)
    {
        var ws = package.Workbook.Worksheets.Add("Мониторинг");

        ws.Cells[1, 1].Value = "Мониторинг рабочих мест — статистика";
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1, 1, 4].Merge = true;

        var row = 3;
        AddHeaderRow(ws, row, "Показатель", "Значение");
        row++;

        ws.Cells[row, 1].Value = "Всего записей";
        ws.Cells[row, 2].Value = stats.TotalRecords;
        row++;
        ws.Cells[row, 1].Value = "Нарушения";
        ws.Cells[row, 2].Value = stats.Violations;
        row++;
        ws.Cells[row, 1].Value = "Соответствие нормам (%)";
        ws.Cells[row, 2].Value = stats.ComplianceRate;
        ws.Cells[row, 2].Style.Numberformat.Format = "0.0";
        row += 2;

        ws.Cells[row, 1].Value = "По месяцам";
        ws.Cells[row, 1].Style.Font.Bold = true;
        row++;
        AddHeaderRow(ws, row, "Месяц", "Всего", "Нарушения");
        row++;

        foreach (var m in stats.ByMonth)
        {
            ws.Cells[row, 1].Value = m.Key;
            ws.Cells[row, 2].Value = m.Value;
            ws.Cells[row, 3].Value = stats.ViolationsByMonth.GetValueOrDefault(m.Key);
            row++;
        }

        ws.Column(1).Width = 25;
        ws.Column(2).Width = 15;
        ws.Column(3).Width = 15;
    }

    private static void AddBriefingSheet(ExcelPackage package, BriefingAnalytics stats)
    {
        var ws = package.Workbook.Worksheets.Add("Инструктажи");

        ws.Cells[1, 1].Value = "Инструктажи — статистика";
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1, 1, 3].Merge = true;

        var row = 3;
        AddHeaderRow(ws, row, "Показатель", "Значение");
        row++;

        ws.Cells[row, 1].Value = "Всего";
        ws.Cells[row, 2].Value = stats.Total;
        row++;
        ws.Cells[row, 1].Value = "Завершено";
        ws.Cells[row, 2].Value = stats.Completed;
        row++;
        ws.Cells[row, 1].Value = "Ожидают";
        ws.Cells[row, 2].Value = stats.Pending;
        row++;
        ws.Cells[row, 1].Value = "Процент завершения";
        ws.Cells[row, 2].Value = stats.CompletionRate;
        ws.Cells[row, 2].Style.Numberformat.Format = "0.0";
        row += 2;

        ws.Cells[row, 1].Value = "По типу";
        ws.Cells[row, 1].Style.Font.Bold = true;
        row++;
        AddHeaderRow(ws, row, "Тип инструктажа", "Количество", "Доля %");
        row++;

        foreach (var t in stats.ByType.OrderByDescending(x => x.Value))
        {
            ws.Cells[row, 1].Value = t.Key;
            ws.Cells[row, 2].Value = t.Value;
            ws.Cells[row, 3].Value = stats.Total > 0 ? Math.Round(100.0 * t.Value / stats.Total, 1) : 0;
            ws.Cells[row, 3].Style.Numberformat.Format = "0.0";
            row++;
        }

        ws.Column(1).Width = 30;
        ws.Column(2).Width = 15;
        ws.Column(3).Width = 15;
    }

    private static void AddCertificateSheet(ExcelPackage package, CertificateAnalytics stats)
    {
        var ws = package.Workbook.Worksheets.Add("Удостоверения");

        ws.Cells[1, 1].Value = "Удостоверения — статистика";
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1, 1, 3].Merge = true;

        var row = 3;
        AddHeaderRow(ws, row, "Показатель", "Значение");
        row++;

        ws.Cells[row, 1].Value = "Всего";
        ws.Cells[row, 2].Value = stats.Total;
        row++;
        ws.Cells[row, 1].Value = "Действующие";
        ws.Cells[row, 2].Value = stats.Active;
        row++;
        ws.Cells[row, 1].Value = "Истекшие";
        ws.Cells[row, 2].Value = stats.Expired;
        row++;
        ws.Cells[row, 1].Value = "Истекают в течение 30 дней";
        ws.Cells[row, 2].Value = stats.ExpiringSoon;
        row++;

        ws.Column(1).Width = 35;
        ws.Column(2).Width = 15;
    }

    private static void AddEmployeeDistributionSheet(ExcelPackage package, AnalyticsSummary summary)
    {
        var ws = package.Workbook.Worksheets.Add("Распределение");

        ws.Cells[1, 1].Value = "Распределение сотрудников";
        ws.Cells[1, 1].Style.Font.Size = 14;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1, 1, 3].Merge = true;

        var row = 3;
        ws.Cells[row, 1].Value = "По ролям";
        ws.Cells[row, 1].Style.Font.Bold = true;
        row++;
        AddHeaderRow(ws, row, "Роль", "Количество", "Доля %");
        row++;

        foreach (var r in summary.RoleDistribution.OrderByDescending(x => x.Value))
        {
            ws.Cells[row, 1].Value = r.Key;
            ws.Cells[row, 2].Value = r.Value;
            ws.Cells[row, 3].Value = summary.TotalEmployees > 0
                ? Math.Round(100.0 * r.Value / summary.TotalEmployees, 1) : 0;
            ws.Cells[row, 3].Style.Numberformat.Format = "0.0";
            row++;
        }

        row += 2;
        ws.Cells[row, 1].Value = "По отделам";
        ws.Cells[row, 1].Style.Font.Bold = true;
        row++;
        AddHeaderRow(ws, row, "Отдел", "Количество", "Доля %");
        row++;

        foreach (var d in summary.EmployeesByDepartment.OrderByDescending(x => x.Value))
        {
            ws.Cells[row, 1].Value = d.Key;
            ws.Cells[row, 2].Value = d.Value;
            ws.Cells[row, 3].Value = summary.TotalEmployees > 0
                ? Math.Round(100.0 * d.Value / summary.TotalEmployees, 1) : 0;
            ws.Cells[row, 3].Style.Numberformat.Format = "0.0";
            row++;
        }

        ws.Column(1).Width = 35;
        ws.Column(2).Width = 15;
        ws.Column(3).Width = 15;
    }

    private static void AddHeaderRow(ExcelWorksheet ws, int row, params string[] headers)
    {
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cells[row, i + 1];
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(220, 230, 241));
            cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
        }
    }
}
