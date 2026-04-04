namespace Diploma1.Domain.Entities;

public class Briefing
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BriefingType { get; set; } = "Вводный";
    public string Department { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public string InstructorEmail { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
    public string ChecklistJson { get; set; } = "[]";
    public string ConfirmationsJson { get; set; } = "[]";
}
