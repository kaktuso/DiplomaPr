using Diploma1.Application.Common;

namespace Diploma1.Application.Interfaces;

public interface IAttestationUseCaseService
{
    Task<UseCaseResult> AssignAsync(List<Guid> employeeIds, List<Guid> departmentIds, Guid? responsibleEngineerId, DateTime date, bool prioritizeByExpiry);
    Task<UseCaseResult> CompleteAsync(Guid id);
    Task<UseCaseResult> CancelAsync(Guid id);
}
