using Diploma1.Domain.Enums;

namespace Diploma1.Application.DTO;

public class AttestationIndexRowDto
{
    public Guid Id { get; set; }
    public string EmployeeFullName { get; set; } = string.Empty;
    public string ResponsibleEngineerFullName { get; set; } = "-";
    public DateTime Date { get; set; }
    public AttestationStatus Status { get; set; }
    public int? ScorePercent { get; set; }
}

public class AttestationResultRowDto
{
    public string EmployeeFullName { get; set; } = string.Empty;
    public int Correct { get; set; }
    public int Total { get; set; }
    public int ScorePercent { get; set; }
    public bool Passed { get; set; }
    public DateTime Date { get; set; }
}
