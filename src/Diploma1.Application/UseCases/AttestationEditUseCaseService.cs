using Diploma1.Application.Common;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class AttestationEditUseCaseService : IAttestationEditUseCaseService
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;

    public AttestationEditUseCaseService(IAttestationService attestationService, IEmployeeService employeeService)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
    }

    public async Task<UseCaseResult<AttestationEditDataDto>> GetEditDataAsync(Guid id)
    {
        var dto = await _attestationService.GetByIdAsync(id);
        if (dto is null)
            return UseCaseResult<AttestationEditDataDto>.Fail("Аттестация не найдена.");

        var all = (await _employeeService.GetAllAsync()).ToList();
        return UseCaseResult<AttestationEditDataDto>.Success(new AttestationEditDataDto
        {
            Attestation = dto,
            Employees = all,
            Engineers = all.Where(x => x.Role == Role.SafetyEngineer || x.Role == Role.Administrator).ToList()
        });
    }

    public async Task<UseCaseResult> UpdateAsync(Guid id, Guid employeeId, Guid? responsibleEngineerId, DateTime date, string status)
    {
        if (!Enum.TryParse<AttestationStatus>(status, out var parsedStatus))
            return UseCaseResult.Fail("Некорректный статус аттестации.");

        await _attestationService.UpdateAsync(new AttestationDto
        {
            Id = id,
            EmployeeId = employeeId,
            ResponsibleEngineerId = responsibleEngineerId,
            Date = date,
            Status = parsedStatus
        });

        return UseCaseResult.Success();
    }
}
