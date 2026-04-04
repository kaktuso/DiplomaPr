namespace Diploma1.Domain.ValueObjects;

/// <summary>
/// Value Object для показателя температуры (°C).
/// Обеспечивает валидацию допустимого диапазона и операции сравнения.
/// </summary>
public record Temperature
{
    /// <summary>
    /// Абсолютный минимум температуры, который может быть зафиксирован на рабочем месте (°C).
    /// </summary>
    public const double AbsoluteMinimum = -60.0;

    /// <summary>
    /// Абсолютный максимум температуры, который может быть зафиксирован на рабочем месте (°C).
    /// </summary>
    public const double AbsoluteMaximum = 80.0;

    /// <summary>
    /// Значение температуры в градусах Цельсия.
    /// </summary>
    public double Value { get; }

    private Temperature(double value)
    {
        Value = value;
    }

    /// <summary>
    /// Создаёт объект Temperature из числового значения.
    /// </summary>
    /// <param name="celsius">Значение в °C.</param>
    /// <returns>Валидный объект Temperature.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Если значение выходит за пределы допустимого диапазона.
    /// </exception>
    public static Temperature Create(double celsius)
    {
        if (celsius < AbsoluteMinimum || celsius > AbsoluteMaximum)
            throw new ArgumentOutOfRangeException(
                nameof(celsius),
                celsius,
                $"Температура должна быть в диапазоне от {AbsoluteMinimum}°C до {AbsoluteMaximum}°C. " +
                $"Получено: {celsius}°C.");

        return new Temperature(Math.Round(celsius, 1));
    }

    /// <summary>
    /// Пытается создать объект Temperature.
    /// </summary>
    public static bool TryCreate(double celsius, out Temperature? result)
    {
        result = null;

        if (celsius < AbsoluteMinimum || celsius > AbsoluteMaximum)
            return false;

        result = new Temperature(Math.Round(celsius, 1));
        return true;
    }

    /// <summary>
    /// Проверяет, находится ли температура в указанном нормативном диапазоне.
    /// </summary>
    /// <param name="minNorm">Нижняя граница нормы (°C).</param>
    /// <param name="maxNorm">Верхняя граница нормы (°C).</param>
    /// <returns>true, если температура в норме.</returns>
    public bool IsWithinNorm(double minNorm, double maxNorm)
    {
        if (minNorm > maxNorm)
            throw new ArgumentException(
                $"Минимальная граница нормы ({minNorm}) не может быть больше максимальной ({maxNorm}).");

        return Value >= minNorm && Value <= maxNorm;
    }

    /// <summary>
    /// Возвращает отклонение от ближайшей границы нормы.
    /// Положительное значение — превышение, отрицательное — ниже нормы, 0 — в норме.
    /// </summary>
    public double DeviationFromNorm(double minNorm, double maxNorm)
    {
        if (Value < minNorm) return Value - minNorm;
        if (Value > maxNorm) return Value - maxNorm;
        return 0.0;
    }

    /// <summary>
    /// Конвертирует значение в Фаренгейты.
    /// </summary>
    public double ToFahrenheit() => Math.Round(Value * 9.0 / 5.0 + 32.0, 1);

    /// <summary>
    /// Конвертирует значение в Кельвины.
    /// </summary>
    public double ToKelvin() => Math.Round(Value + 273.15, 2);

    /// <summary>
    /// Определяет категорию комфортности для рабочего места
    /// (согласно типовым нормам охраны труда РБ).
    /// </summary>
    public string GetComfortCategory()
    {
        return Value switch
        {
            < 10.0 => "Холодно (ниже допустимых норм)",
            < 18.0 => "Прохладно (пограничная зона)",
            <= 24.0 => "Комфортная температура",
            <= 28.0 => "Тепло (пограничная зона)",
            _ => "Жарко (превышение допустимых норм)"
        };
    }

    public override string ToString() => $"{Value}°C";
}
