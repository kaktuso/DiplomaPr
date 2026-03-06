namespace Diploma1.Web.Models;

public class DashboardSummaryDto
{
    public int Employees { get; set; }
    public int Departments { get; set; }
    public int Workplaces { get; set; }
    public int ActiveAttestations { get; set; }
    public int PassedAttestations { get; set; }
    public int FailedAttestations { get; set; }
    public int MonitoringViolations { get; set; }
    public DateTime GeneratedAt { get; set; }
}
