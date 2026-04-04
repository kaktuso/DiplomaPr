namespace Diploma1.Application.Validators;

/// <summary>
/// Допустимые типы инструктажей.
/// </summary>
public static class BriefingTypes
{
    public const string Introductory = "Вводный";
    public const string Primary = "Первичный";
    public const string Repeated = "Повторный";
    public const string Unscheduled = "Внеплановый";
    public const string Targeted = "Целевой";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Introductory, Primary, Repeated, Unscheduled, Targeted
    };
}

/// <summary>
/// Ручной валидатор для формы назначения инструктажа.
/// </summary>
public sealed class BriefingAssignValidator
{
    /// <summary>
    /// Максимальная длина темы инструктажа.
    /// </summary>
    private const int MaxTitleLength = 200;

    /// <summary>
    /// Максимальная длина названия отдела.
    /// </summary>
    private const int MaxDepartmentLength = 100;

    public ValidationResult Validate(
        string? title,
        string? briefingType,
        string? department,
        DateTime date,
        Guid instructorId)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNotEmpty(result, title, "Title", "Тема инструктажа");
        ValidationHelper.RequireMaxLength(result, title, MaxTitleLength, "Title", "Тема инструктажа");
        ValidationHelper.RequireMinLength(result, title, 3, "Title", "Тема инструктажа");

        ValidationHelper.RequireNotEmpty(result, briefingType, "BriefingType", "Тип инструктажа");
        ValidationHelper.RequireOneOf(result, briefingType, BriefingTypes.All, "BriefingType", "Тип инструктажа");

        ValidationHelper.RequireNotEmpty(result, department, "Department", "Отдел");
        ValidationHelper.RequireMaxLength(result, department, MaxDepartmentLength, "Department", "Отдел");

        ValidationHelper.RequireValidDate(result, date, "Date", "Дата проведения");
        ValidationHelper.RequireNotInPast(result, date, "Date", "Дата проведения");

        ValidationHelper.RequireNonEmptyGuid(result, instructorId, "InstructorId", "Ответственный");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для завершения инструктажа.
/// </summary>
public sealed class BriefingCompleteValidator
{
    public ValidationResult Validate(Guid briefingId, string? currentUserEmail, bool isAdmin)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, briefingId, "BriefingId", "Идентификатор инструктажа");
        ValidationHelper.RequireNotEmpty(result, currentUserEmail, "CurrentUserEmail", "Email текущего пользователя");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для обновления чек-листа инструктажа.
/// </summary>
public sealed class BriefingChecklistValidator
{
    public ValidationResult Validate(Guid briefingId, IReadOnlyList<bool>? states, string? currentUserEmail)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, briefingId, "BriefingId", "Идентификатор инструктажа");

        if (states is null || states.Count == 0)
            result.AddError("States", "Состояния чек-листа не переданы.");

        ValidationHelper.RequireNotEmpty(result, currentUserEmail, "CurrentUserEmail", "Email текущего пользователя");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для подтверждения участия в инструктаже.
/// </summary>
public sealed class BriefingConfirmParticipationValidator
{
    public ValidationResult Validate(Guid briefingId, string? userName, string? email)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, briefingId, "BriefingId", "Идентификатор инструктажа");
        ValidationHelper.RequireNotEmpty(result, userName, "UserName", "Имя пользователя");
        ValidationHelper.RequireValidEmail(result, email, "Email", "Email пользователя");

        return result;
    }
}
