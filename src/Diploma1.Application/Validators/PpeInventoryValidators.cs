namespace Diploma1.Application.Validators;

/// <summary>
/// Допустимые типы инвентаризации СИЗ.
/// </summary>
public static class PpeInventoryTypes
{
    public const string Planned = "Плановая";
    public const string Unscheduled = "Внеплановая";
    public const string Annual = "Годовая";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Planned, Unscheduled, Annual
    };
}

/// <summary>
/// Ручной валидатор для создания инвентаризации СИЗ.
/// </summary>
public sealed class PpeInventoryCreateValidator
{
    private const int MaxDepartmentLength = 100;

    public ValidationResult Validate(
        string? inventoryType,
        string? department,
        Guid responsibleId,
        DateTime inventoryDate)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNotEmpty(result, inventoryType, "InventoryType", "Тип инвентаризации");
        ValidationHelper.RequireOneOf(result, inventoryType, PpeInventoryTypes.All, "InventoryType", "Тип инвентаризации");

        ValidationHelper.RequireNotEmpty(result, department, "Department", "Отдел");
        ValidationHelper.RequireMaxLength(result, department, MaxDepartmentLength, "Department", "Отдел");

        ValidationHelper.RequireNonEmptyGuid(result, responsibleId, "ResponsibleId", "Ответственный");

        ValidationHelper.RequireValidDate(result, inventoryDate, "InventoryDate", "Дата инвентаризации");
        ValidationHelper.RequireNotInPast(result, inventoryDate, "InventoryDate", "Дата инвентаризации");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для обновления прогресса инвентаризации.
/// </summary>
public sealed class PpeInventoryProgressValidator
{
    private const int MaxConclusionLength = 500;

    public ValidationResult Validate(
        Guid inventoryId,
        IReadOnlyList<bool>? checklistStates,
        int totalItems,
        int defectiveItems,
        string? conclusion,
        string? currentUserEmail)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, inventoryId, "InventoryId", "Идентификатор инвентаризации");

        if (checklistStates is null || checklistStates.Count == 0)
            result.AddError("ChecklistStates", "Состояния чек-листа не переданы.");

        ValidationHelper.RequireNonNegative(result, totalItems, "TotalItems", "Общее количество СИЗ");
        ValidationHelper.RequireNonNegative(result, defectiveItems, "DefectiveItems", "Количество негодных СИЗ");

        if (defectiveItems > totalItems && totalItems >= 0 && defectiveItems >= 0)
            result.AddError("DefectiveItems",
                $"Количество негодных СИЗ ({defectiveItems}) не может превышать общее количество ({totalItems}).");

        ValidationHelper.RequireMaxLength(result, conclusion, MaxConclusionLength, "Conclusion", "Заключение");
        ValidationHelper.RequireNotEmpty(result, currentUserEmail, "CurrentUserEmail", "Email текущего пользователя");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для завершения инвентаризации.
/// </summary>
public sealed class PpeInventoryCompleteValidator
{
    public ValidationResult Validate(Guid inventoryId, string? currentUserEmail)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, inventoryId, "InventoryId", "Идентификатор инвентаризации");
        ValidationHelper.RequireNotEmpty(result, currentUserEmail, "CurrentUserEmail", "Email текущего пользователя");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для подтверждения участия в инвентаризации.
/// </summary>
public sealed class PpeInventoryConfirmParticipationValidator
{
    public ValidationResult Validate(Guid inventoryId, string? userName, string? email)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, inventoryId, "InventoryId", "Идентификатор инвентаризации");
        ValidationHelper.RequireNotEmpty(result, userName, "UserName", "Имя пользователя");
        ValidationHelper.RequireValidEmail(result, email, "Email", "Email пользователя");

        return result;
    }
}
