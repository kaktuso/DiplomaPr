using Diploma1.Application.Common;
using Diploma1.Application.DTO;

namespace Diploma1.Application.Interfaces;

public interface ITestAttestationUseCaseService
{
    Task<UseCaseResult> ApplyTestResultAsync(EmployeeDto employee, int correct, int total);
}
