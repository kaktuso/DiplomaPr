using Diploma1.Application.Common;
using Diploma1.Application.DTO;

namespace Diploma1.Application.Interfaces;

public interface IAttestationEditUseCaseService
{
    Task<UseCaseResult<AttestationEditDataDto>> GetEditDataAsync(Guid id);
    Task<UseCaseResult> UpdateAsync(Guid id, Guid employeeId, Guid? responsibleEngineerId, DateTime date, string status);
}
