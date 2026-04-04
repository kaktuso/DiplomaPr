using System.Text.RegularExpressions;

namespace Diploma1.Domain.ValueObjects;

/// <summary>
/// Value Object для номера телефона.
/// Валидирует формат и нормализует к единообразному представлению.
/// </summary>
public record PhoneNumber
{
    private static readonly Regex PhoneRegex = new(
        @"^\+?\d{7,15}$",
        RegexOptions.Compiled);

    /// <summary>
    /// Нормализованный номер телефона (только цифры и начальный '+').
    /// </summary>
    public string Value { get; }

    private PhoneNumber(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Создаёт объект PhoneNumber из строки.
    /// Допустимые форматы: +375291234567, 80291234567, 375291234567 и т.п.
    /// </summary>
    /// <param name="raw">Исходная строка с номером телефона.</param>
    /// <returns>Валидный объект PhoneNumber.</returns>
    /// <exception cref="ArgumentException">Если строка пуста или не соответствует формату.</exception>
    public static PhoneNumber Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException("Номер телефона не может быть пустым.", nameof(raw));

        var normalized = Normalize(raw);

        if (!PhoneRegex.IsMatch(normalized))
            throw new ArgumentException(
                $"Некорректный формат номера телефона: '{raw}'. Ожидается от 7 до 15 цифр, " +
                "допускается начальный символ '+'.",
                nameof(raw));

        return new PhoneNumber(normalized);
    }

    /// <summary>
    /// Пытается создать объект PhoneNumber. Возвращает false, если формат некорректен.
    /// </summary>
    public static bool TryCreate(string raw, out PhoneNumber? result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var normalized = Normalize(raw);

        if (!PhoneRegex.IsMatch(normalized))
            return false;

        result = new PhoneNumber(normalized);
        return true;
    }

    /// <summary>
    /// Проверяет, является ли строка валидным номером телефона без выброса исключений.
    /// </summary>
    public static bool IsValid(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var normalized = Normalize(raw);
        return PhoneRegex.IsMatch(normalized);
    }

    /// <summary>
    /// Возвращает номер в формате +X (XXX) XXX-XX-XX, если длина позволяет.
    /// Иначе возвращает нормализованное значение.
    /// </summary>
    public string ToFormattedString()
    {
        var digits = Value.StartsWith('+') ? Value[1..] : Value;

        if (digits.Length == 12)
        {
            return $"+{digits[..3]} ({digits[3..5]}) {digits[5..8]}-{digits[8..10]}-{digits[10..12]}";
        }

        if (digits.Length == 11)
        {
            return $"+{digits[0]} ({digits[1..4]}) {digits[4..7]}-{digits[7..9]}-{digits[9..11]}";
        }

        if (digits.Length == 10)
        {
            return $"({digits[..3]}) {digits[3..6]}-{digits[6..8]}-{digits[8..10]}";
        }

        return Value;
    }

    public override string ToString() => Value;

    /// <summary>
    /// Удаляет из строки все символы, не являющиеся цифрами, кроме начального '+'.
    /// </summary>
    private static string Normalize(string raw)
    {
        var trimmed = raw.Trim();
        var startsWithPlus = trimmed.StartsWith('+');
        var digitsOnly = new string(trimmed.Where(char.IsDigit).ToArray());

        return startsWithPlus ? "+" + digitsOnly : digitsOnly;
    }
}
