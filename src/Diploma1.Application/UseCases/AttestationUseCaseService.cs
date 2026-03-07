using Diploma1.Application.Common;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class AttestationUseCaseService : IAttestationUseCaseService
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly INotificationGateway _notification;

    public AttestationUseCaseService(
        IAttestationService attestationService,
        IEmployeeService employeeService,
        INotificationGateway notification)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _notification = notification;
    }

    public async Task<UseCaseResult> AssignAsync(List<Guid> employeeIds, List<Guid> departmentIds, Guid? responsibleEngineerId, DateTime date, bool prioritizeByExpiry)
    {
        var allEmployees = (await _employeeService.GetAllAsync()).ToList();
        var selected = allEmployees.Where(e => employeeIds.Contains(e.Id)).ToList();

        if (departmentIds.Any())
        {
            selected.AddRange(allEmployees.Where(e => departmentIds.Contains(e.DepartmentId)));
            selected = selected.GroupBy(x => x.Id).Select(g => g.First()).ToList();
        }

        if (!selected.Any())
            return UseCaseResult.Fail("Не выбраны сотрудники для назначения аттестации.");

        if (prioritizeByExpiry)
        {
            var allAtt = (await _attestationService.GetAllAsync()).ToList();
            selected = selected
                .OrderBy(e => allAtt
                    .Where(a => a.EmployeeId == e.Id && a.Status == AttestationStatus.Passed)
                    .OrderByDescending(a => a.Date)
                    .Select(a => a.Date.AddYears(1))
                    .FirstOrDefault(DateTime.MinValue))
                .ToList();
        }

        var responsible = responsibleEngineerId.HasValue
            ? allEmployees.FirstOrDefault(x => x.Id == responsibleEngineerId.Value)
            : null;

        foreach (var employee in selected)
        {
            var dto = new AttestationDto
            {
                EmployeeId = employee.Id,
                ResponsibleEngineerId = responsibleEngineerId,
                Date = date,
                Status = AttestationStatus.InProgress
            };

            await _attestationService.CreateAsync(dto);

            await _notification.SendAsync(employee.Email,
                "Назначена аттестация",
                $"Вам назначена аттестация на {date:dd.MM.yyyy}. Подготовьтесь к тестированию.");

            if (responsible is not null && !string.IsNullOrWhiteSpace(responsible.Email))
            {
                await _notification.SendAsync(responsible.Email,
                    "Назначены ответственным за аттестацию",
                    $"Вы назначены ответственным за аттестацию сотрудника {employee.FirstName} {employee.LastName} на {date:dd.MM.yyyy}.");
            }
        }

        return UseCaseResult.Success();
    }

    public async Task<UseCaseResult> CompleteAsync(Guid id)
    {
        var attestation = await _attestationService.GetByIdAsync(id);
        if (attestation is null)
            return UseCaseResult.Fail("Аттестация не найдена.");

        attestation.Status = AttestationStatus.Passed;
        await _attestationService.UpdateAsync(attestation);
        return UseCaseResult.Success();
    }

    public async Task<UseCaseResult> CancelAsync(Guid id)
    {
        var attestation = await _attestationService.GetByIdAsync(id);
        if (attestation is null)
            return UseCaseResult.Success();

        await _attestationService.DeleteAsync(id);
        return UseCaseResult.Success();
    }
}
