using Diploma1.Application.Common;

namespace Diploma1.Application.Validators;

/// <summary>
/// Результат валидации поля формы.
/// </summary>
public sealed class FieldValidationError
{
    /// <summary>
    /// Имя поля, содержащего ошибку.
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// Сообщение об ошибке.
    /// </summary>
    public string Message { get; }

    public FieldValidationError(string fieldName, string message)
    {
        FieldName = fieldName;
        Message = message;
    }

    public override string ToString() => $"{FieldName}: {Message}";
}

/// <summary>
/// Результат валидации с коллекцией ошибок по полям.
/// </summary>
public sealed class ValidationResult
{
    private readonly List<FieldValidationError> _errors = new();

    /// <summary>
    /// Список ошибок валидации.
    /// </summary>
    public IReadOnlyList<FieldValidationError> Errors => _errors;

    /// <summary>
    /// Валидация пройдена успешно (нет ошибок).
    /// </summary>
    public bool IsValid => _errors.Count == 0;

    /// <summary>
    /// Добавляет ошибку валидации.
    /// </summary>
    public void AddError(string fieldName, string message)
        => _errors.Add(new FieldValidationError(fieldName, message));

    /// <summary>
    /// Объединяет с другим результатом валидации.
    /// </summary>
    public void Merge(ValidationResult other)
        => _errors.AddRange(other._errors);

    /// <summary>
    /// Возвращает все ошибки в виде одной строки.
    /// </summary>
    public string ToSummaryString()
        => string.Join("; ", _errors.Select(e => e.Message));

    /// <summary>
    /// Конвертирует в UseCaseResult. Если есть ошибки — Fail, иначе Success.
    /// </summary>
    public UseCaseResult ToUseCaseResult()
        => IsValid
            ? UseCaseResult.Success()
            : UseCaseResult.Fail(ToSummaryString());

    /// <summary>
    /// Возвращает ошибки только для указанного поля.
    /// </summary>
    public IReadOnlyList<FieldValidationError> ErrorsFor(string fieldName)
        => _errors.Where(e => string.Equals(e.FieldName, fieldName, StringComparison.OrdinalIgnoreCase)).ToList();

    /// <summary>
    /// Проверяет, есть ли ошибки для указанного поля.
    /// </summary>
    public bool HasErrorsFor(string fieldName)
        => _errors.Any(e => string.Equals(e.FieldName, fieldName, StringComparison.OrdinalIgnoreCase));
}

/// <summary>
/// Базовый интерфейс валидатора.
/// </summary>
/// <typeparam name="T">Тип валидируемого объекта.</typeparam>
public interface IManualValidator<in T>
{
    ValidationResult Validate(T input);
}
