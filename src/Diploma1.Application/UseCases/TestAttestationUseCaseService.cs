using Diploma1.Application.Common;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;

namespace Diploma1.Application.UseCases;

public class TestAttestationUseCaseService : ITestAttestationUseCaseService
{
    private readonly IAttestationService _attestationService;
    private readonly IEmployeeService _employeeService;
    private readonly INotificationGateway _notification;

    public TestAttestationUseCaseService(
        IAttestationService attestationService,
        IEmployeeService employeeService,
        INotificationGateway notification)
    {
        _attestationService = attestationService;
        _employeeService = employeeService;
        _notification = notification;
    }

    public async Task<UseCaseResult> ApplyTestResultAsync(EmployeeDto employee, int correct, int total)
    {
        if (total <= 0)
            return UseCaseResult.Fail("Некорректное количество вопросов теста.");

        var score = correct * 100 / Math.Max(1, total);
        var inProgress = (await _attestationService.GetAllAsync())
            .Where(a => a.EmployeeId == employee.Id && a.Status == AttestationStatus.InProgress)
            .ToList();

        foreach (var attestation in inProgress)
        {
            if (score >= 70)
            {
                attestation.Status = AttestationStatus.Passed;
                attestation.NextAttemptDate = null;
            }
            else
            {
                attestation.Status = AttestationStatus.Failed;
                attestation.NextAttemptDate = DateTime.UtcNow.AddHours(24);
            }

            await _attestationService.UpdateAsync(attestation);
        }

        var engineers = (await _employeeService.GetAllAsync())
            .Where(e => e.Role == Role.SafetyEngineer || e.Role == Role.Administrator)
            .Select(e => e.Email)
            .Distinct()
            .ToList();

        foreach (var engineerEmail in engineers)
        {
            await _notification.SendAsync(
                engineerEmail,
                "Результат тестирования сотрудника",
                $"Сотрудник {employee.FirstName} {employee.LastName} завершил тест: {correct}/{total} ({score}%).");
        }

        return UseCaseResult.Success();
    }
}
