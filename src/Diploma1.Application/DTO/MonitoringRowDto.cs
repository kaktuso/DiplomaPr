namespace Diploma1.Application.DTO;

public class MonitoringRowDto
{
    public DateTime Date { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Workplace { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public double Illumination { get; set; }
    public double Noise { get; set; }
    public double Humidity { get; set; }
    public bool IsViolation { get; set; }
    public string? ViolationDescription { get; set; }
}
