using Diploma1.Application.DTO;

namespace Diploma1.Application.Validators;

/// <summary>
/// Ручной валидатор для формы назначения аттестации.
/// </summary>
public sealed class AttestationAssignValidator
{
    /// <summary>
    /// Валидирует входные параметры назначения аттестации.
    /// </summary>
    /// <param name="employeeIds">Идентификаторы выбранных сотрудников.</param>
    /// <param name="departmentIds">Идентификаторы выбранных отделов.</param>
    /// <param name="responsibleEngineerId">ID ответственного инженера (опционально).</param>
    /// <param name="date">Дата проведения аттестации.</param>
    public ValidationResult Validate(
        List<Guid> employeeIds,
        List<Guid> departmentIds,
        Guid? responsibleEngineerId,
        DateTime date)
    {
        var result = new ValidationResult();

        if ((employeeIds is null || employeeIds.Count == 0) && (departmentIds is null || departmentIds.Count == 0))
        {
            result.AddError("EmployeeIds",
                "Необходимо выбрать хотя бы одного сотрудника или один отдел для назначения аттестации.");
        }

        if (employeeIds is not null)
        {
            for (int i = 0; i < employeeIds.Count; i++)
            {
                if (employeeIds[i] == Guid.Empty)
                    result.AddError($"EmployeeIds[{i}]", $"Идентификатор сотрудника #{i + 1} не задан.");
            }

            var duplicates = employeeIds
                .Where(x => x != Guid.Empty)
                .GroupBy(x => x)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicates.Count > 0)
                result.AddError("EmployeeIds", $"Обнаружены дублирующиеся сотрудники ({duplicates.Count} шт.).");
        }

        if (departmentIds is not null)
        {
            for (int i = 0; i < departmentIds.Count; i++)
            {
                if (departmentIds[i] == Guid.Empty)
                    result.AddError($"DepartmentIds[{i}]", $"Идентификатор отдела #{i + 1} не задан.");
            }
        }

        ValidationHelper.RequireValidDate(result, date, "Date", "Дата аттестации");
        ValidationHelper.RequireNotInPast(result, date, "Date", "Дата аттестации");

        if (date != default)
        {
            var maxFutureDate = DateTime.Today.AddYears(2);
            if (date > maxFutureDate)
                result.AddError("Date", $"Дата аттестации не может быть позже {maxFutureDate:dd.MM.yyyy}.");
        }

        return result;
    }
}

/// <summary>
/// Ручной валидатор для формы завершения аттестации.
/// </summary>
public sealed class AttestationCompleteValidator
{
    public ValidationResult Validate(Guid attestationId)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, attestationId, "AttestationId", "Идентификатор аттестации");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для формы применения результата теста.
/// </summary>
public sealed class TestResultValidator
{
    public ValidationResult Validate(Guid employeeId, int correct, int total)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, employeeId, "EmployeeId", "Сотрудник");
        ValidationHelper.RequirePositive(result, total, "Total", "Общее количество вопросов");
        ValidationHelper.RequireNonNegative(result, correct, "Correct", "Количество правильных ответов");

        if (correct > total && total > 0)
            result.AddError("Correct", $"Количество правильных ответов ({correct}) не может превышать общее ({total}).");

        return result;
    }
}
