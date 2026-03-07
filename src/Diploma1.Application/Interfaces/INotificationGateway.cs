namespace Diploma1.Application.Interfaces;

public interface INotificationGateway
{
    Task SendAsync(string to, string subject, string body);
    Task SendBulkAsync(IEnumerable<string> to, string subject, string body);
}
