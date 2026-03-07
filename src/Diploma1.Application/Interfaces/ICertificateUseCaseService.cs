using Diploma1.Application.Common;

namespace Diploma1.Application.Interfaces;

public interface ICertificateUseCaseService
{
    Task<UseCaseResult> SubmitAsync(string employeeUserName, string employeeEmail, string title, string comment, DateTime? expiryDate, string fileName, string contentType, byte[] fileContent);
    Task<UseCaseResult> ApproveAsync(Guid id);
    Task<UseCaseResult> DeleteAsync(Guid id, string currentUserEmail, bool canDeleteAny);
}
