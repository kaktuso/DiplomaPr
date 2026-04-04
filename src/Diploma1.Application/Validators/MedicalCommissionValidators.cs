namespace Diploma1.Application.Validators;

/// <summary>
/// Допустимые типы медкомиссий.
/// </summary>
public static class MedicalCommissionTypes
{
    public const string Preliminary = "Предварительная";
    public const string Periodic = "Периодическая";
    public const string Extraordinary = "Внеочередная";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Preliminary, Periodic, Extraordinary
    };
}

/// <summary>
/// Ручной валидатор для назначения медкомиссии.
/// </summary>
public sealed class MedicalCommissionAssignValidator
{
    private const int MaxResultLength = 300;

    public ValidationResult Validate(
        Guid employeeId,
        Guid doctorId,
        string? commissionType,
        DateTime commissionDate,
        string? result)
    {
        var validationResult = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(validationResult, employeeId, "EmployeeId", "Сотрудник");
        ValidationHelper.RequireNonEmptyGuid(validationResult, doctorId, "DoctorId", "Врач");

        ValidationHelper.RequireNotEmpty(validationResult, commissionType, "CommissionType", "Тип медкомиссии");
        ValidationHelper.RequireOneOf(validationResult, commissionType, MedicalCommissionTypes.All, "CommissionType", "Тип медкомиссии");

        ValidationHelper.RequireValidDate(validationResult, commissionDate, "CommissionDate", "Дата медкомиссии");
        ValidationHelper.RequireNotInPast(validationResult, commissionDate, "CommissionDate", "Дата медкомиссии");

        if (commissionDate != default)
        {
            var maxFutureDate = DateTime.Today.AddYears(1);
            if (commissionDate > maxFutureDate)
                validationResult.AddError("CommissionDate",
                    $"Дата медкомиссии не может быть позже {maxFutureDate:dd.MM.yyyy}.");
        }

        ValidationHelper.RequireMaxLength(validationResult, result, MaxResultLength, "Result", "Результат");

        if (employeeId == doctorId && employeeId != Guid.Empty)
            validationResult.AddError("DoctorId", "Сотрудник и врач не могут быть одним и тем же лицом.");

        return validationResult;
    }
}

/// <summary>
/// Ручной валидатор для проведения медкомиссии.
/// </summary>
public sealed class MedicalCommissionConductValidator
{
    private const int MaxResultLength = 300;
    private const int MaxConclusionLength = 1000;

    /// <summary>
    /// Допустимые результаты проведения медкомиссии.
    /// </summary>
    public static readonly IReadOnlyList<string> AllowedResults = new[]
    {
        "Годен", "Не годен", "Годен с ограничениями", "Назначено дообследование"
    };

    public ValidationResult Validate(
        Guid commissionId,
        DateTime conductedAt,
        string? result,
        string? conclusion,
        string? currentUserEmail)
    {
        var validationResult = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(validationResult, commissionId, "CommissionId", "Идентификатор медкомиссии");

        ValidationHelper.RequireValidDate(validationResult, conductedAt, "ConductedAt", "Дата проведения");

        if (conductedAt != default && conductedAt.Date > DateTime.Today.AddDays(1))
            validationResult.AddError("ConductedAt", "Дата проведения не может быть в будущем.");

        ValidationHelper.RequireNotEmpty(validationResult, result, "Result", "Результат");
        ValidationHelper.RequireMaxLength(validationResult, result, MaxResultLength, "Result", "Результат");

        if (!string.IsNullOrWhiteSpace(result) && !AllowedResults.Contains(result))
        {
            validationResult.AddError("Result",
                $"Результат «{result}» не входит в список допустимых: {string.Join(", ", AllowedResults)}.");
        }

        ValidationHelper.RequireMaxLength(validationResult, conclusion, MaxConclusionLength, "Conclusion", "Заключение");
        ValidationHelper.RequireNotEmpty(validationResult, currentUserEmail, "CurrentUserEmail", "Email текущего пользователя");

        return validationResult;
    }
}

/// <summary>
/// Ручной валидатор для удаления медкомиссии.
/// </summary>
public sealed class MedicalCommissionDeleteValidator
{
    public ValidationResult Validate(Guid commissionId, string? currentUserEmail)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, commissionId, "CommissionId", "Идентификатор медкомиссии");
        ValidationHelper.RequireNotEmpty(result, currentUserEmail, "CurrentUserEmail", "Email текущего пользователя");

        return result;
    }
}
