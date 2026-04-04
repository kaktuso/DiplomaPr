using Diploma1.Application.Common;
using Diploma1.Application.StoreModels;

namespace Diploma1.Application.Interfaces;

public interface IMedicalCommissionUseCaseService
{
    Task<UseCaseResult> AssignAsync(Guid employeeId, Guid doctorId, string commissionType, DateTime commissionDate, string result);
    Task<UseCaseResult<IReadOnlyList<CertificateItem>>> GetCertificatesAsync(Guid commissionId);
    Task<UseCaseResult> ConductAsync(Guid commissionId, DateTime conductedAt, string result, string? conclusion, string currentUserEmail, bool isAdmin);
    Task<UseCaseResult> DeleteAsync(Guid commissionId, string currentUserEmail, bool isAdmin);
}
