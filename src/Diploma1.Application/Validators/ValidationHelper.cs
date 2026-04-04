namespace Diploma1.Application.Validators;

/// <summary>
/// Вспомогательные методы для проверки строковых полей, дат, числовых диапазонов.
/// Каждый метод добавляет ошибки в переданный ValidationResult.
/// </summary>
public static class ValidationHelper
{
    /// <summary>
    /// Проверяет, что строка не пуста и не состоит из пробелов.
    /// </summary>
    public static void RequireNotEmpty(ValidationResult result, string? value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (string.IsNullOrWhiteSpace(value))
            result.AddError(fieldName, $"Поле «{name}» обязательно для заполнения.");
    }

    /// <summary>
    /// Проверяет максимальную длину строки.
    /// </summary>
    public static void RequireMaxLength(ValidationResult result, string? value, int maxLength, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value is not null && value.Length > maxLength)
            result.AddError(fieldName, $"Поле «{name}» не должно превышать {maxLength} символов (текущая длина: {value.Length}).");
    }

    /// <summary>
    /// Проверяет минимальную длину строки (если она заполнена).
    /// </summary>
    public static void RequireMinLength(ValidationResult result, string? value, int minLength, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (!string.IsNullOrEmpty(value) && value.Length < minLength)
            result.AddError(fieldName, $"Поле «{name}» должно содержать минимум {minLength} символов (текущая длина: {value.Length}).");
    }

    /// <summary>
    /// Проверяет формат email-адреса (базовая проверка).
    /// </summary>
    public static void RequireValidEmail(ValidationResult result, string? value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (string.IsNullOrWhiteSpace(value))
        {
            result.AddError(fieldName, $"Поле «{name}» обязательно для заполнения.");
            return;
        }

        var trimmed = value.Trim();

        if (!trimmed.Contains('@'))
        {
            result.AddError(fieldName, $"Поле «{name}»: некорректный формат email (отсутствует символ @).");
            return;
        }

        var parts = trimmed.Split('@');
        if (parts.Length != 2)
        {
            result.AddError(fieldName, $"Поле «{name}»: некорректный формат email.");
            return;
        }

        if (string.IsNullOrWhiteSpace(parts[0]))
            result.AddError(fieldName, $"Поле «{name}»: пустое имя пользователя в email.");

        if (string.IsNullOrWhiteSpace(parts[1]) || !parts[1].Contains('.'))
            result.AddError(fieldName, $"Поле «{name}»: некорректный домен email.");

        if (trimmed.Length > 254)
            result.AddError(fieldName, $"Поле «{name}»: email не должен превышать 254 символов.");
    }

    /// <summary>
    /// Проверяет, что Guid не равен Guid.Empty.
    /// </summary>
    public static void RequireNonEmptyGuid(ValidationResult result, Guid value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value == Guid.Empty)
            result.AddError(fieldName, $"Поле «{name}» обязательно для заполнения (не выбрано значение).");
    }

    /// <summary>
    /// Проверяет, что Guid? имеет значение и оно не Guid.Empty.
    /// </summary>
    public static void RequireNonEmptyNullableGuid(ValidationResult result, Guid? value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (!value.HasValue || value.Value == Guid.Empty)
            result.AddError(fieldName, $"Поле «{name}» обязательно для заполнения (не выбрано значение).");
    }

    /// <summary>
    /// Проверяет, что дата не является значением по умолчанию.
    /// </summary>
    public static void RequireValidDate(ValidationResult result, DateTime value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value == default)
            result.AddError(fieldName, $"Поле «{name}»: дата не указана.");
    }

    /// <summary>
    /// Проверяет, что дата не в прошлом (с допуском 1 день).
    /// </summary>
    public static void RequireNotInPast(ValidationResult result, DateTime value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value != default && value.Date < DateTime.Today.AddDays(-1))
            result.AddError(fieldName, $"Поле «{name}»: дата не может быть в прошлом ({value:dd.MM.yyyy}).");
    }

    /// <summary>
    /// Проверяет, что дата находится в указанном диапазоне.
    /// </summary>
    public static void RequireDateInRange(ValidationResult result, DateTime value, DateTime min, DateTime max, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value < min || value > max)
            result.AddError(fieldName, $"Поле «{name}»: дата должна быть в диапазоне с {min:dd.MM.yyyy} по {max:dd.MM.yyyy}.");
    }

    /// <summary>
    /// Проверяет, что число находится в указанном диапазоне.
    /// </summary>
    public static void RequireRange(ValidationResult result, double value, double min, double max, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value < min || value > max)
            result.AddError(fieldName, $"Поле «{name}»: значение {value} вне допустимого диапазона ({min}–{max}).");
    }

    /// <summary>
    /// Проверяет, что целое число находится в указанном диапазоне.
    /// </summary>
    public static void RequireRange(ValidationResult result, int value, int min, int max, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value < min || value > max)
            result.AddError(fieldName, $"Поле «{name}»: значение {value} вне допустимого диапазона ({min}–{max}).");
    }

    /// <summary>
    /// Проверяет, что число не отрицательное.
    /// </summary>
    public static void RequireNonNegative(ValidationResult result, int value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value < 0)
            result.AddError(fieldName, $"Поле «{name}»: значение не может быть отрицательным (получено: {value}).");
    }

    /// <summary>
    /// Проверяет, что число не отрицательное (double).
    /// </summary>
    public static void RequireNonNegative(ValidationResult result, double value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value < 0)
            result.AddError(fieldName, $"Поле «{name}»: значение не может быть отрицательным (получено: {value}).");
    }

    /// <summary>
    /// Проверяет, что число положительное (больше нуля).
    /// </summary>
    public static void RequirePositive(ValidationResult result, int value, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (value <= 0)
            result.AddError(fieldName, $"Поле «{name}»: значение должно быть больше нуля (получено: {value}).");
    }

    /// <summary>
    /// Проверяет, что значение входит в список допустимых.
    /// </summary>
    public static void RequireOneOf(ValidationResult result, string? value, IReadOnlyList<string> allowed, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (string.IsNullOrWhiteSpace(value) || !allowed.Contains(value))
            result.AddError(fieldName, $"Поле «{name}»: значение «{value}» не входит в список допустимых ({string.Join(", ", allowed)}).");
    }

    /// <summary>
    /// Проверяет, что размер файла не превышает допустимый.
    /// </summary>
    public static void RequireMaxFileSize(ValidationResult result, long fileSizeBytes, long maxBytes, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (fileSizeBytes > maxBytes)
        {
            var maxMb = maxBytes / (1024.0 * 1024.0);
            var actualMb = fileSizeBytes / (1024.0 * 1024.0);
            result.AddError(fieldName, $"Поле «{name}»: размер файла ({actualMb:F1} МБ) превышает допустимый ({maxMb:F1} МБ).");
        }
    }

    /// <summary>
    /// Проверяет MIME-тип файла на соответствие списку допустимых.
    /// </summary>
    public static void RequireAllowedContentType(ValidationResult result, string? contentType, IReadOnlyList<string> allowed, string fieldName, string? displayName = null)
    {
        var name = displayName ?? fieldName;
        if (string.IsNullOrWhiteSpace(contentType) || !allowed.Any(a => string.Equals(a, contentType, StringComparison.OrdinalIgnoreCase)))
            result.AddError(fieldName, $"Поле «{name}»: недопустимый тип файла «{contentType}». Допустимые: {string.Join(", ", allowed)}.");
    }
}
