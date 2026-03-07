namespace Diploma1.Domain.Entities;

public class TestResult
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public string UserName { get; set; } = string.Empty;
    public int Correct { get; set; }
    public int Total { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
}
