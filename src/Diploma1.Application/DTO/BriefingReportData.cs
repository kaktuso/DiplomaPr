namespace Diploma1.Application.DTO;

/// <summary>
/// DTO для данных отчёта по инструктажу.
/// </summary>
public class BriefingReportData
{
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
}
