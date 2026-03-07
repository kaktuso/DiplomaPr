namespace Diploma1.Domain.Entities;

public class Certificate
{
    public Guid Id { get; set; }
    public string EmployeeUserName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string Status { get; set; } = "Отправлено";
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = Array.Empty<byte>();
    public DateTime? ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
