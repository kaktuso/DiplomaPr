namespace Diploma1.Domain.ValueObjects;

/// <summary>
/// Value Object для показателей условий труда на рабочем месте.
/// Инкапсулирует допустимые нормативные диапазоны и проверку нарушений.
/// </summary>
public record WorkplaceConditions
{
    public double Temperature { get; }
    public double Illumination { get; }
    public double Noise { get; }
    public double Humidity { get; }

    private WorkplaceConditions(double temperature, double illumination, double noise, double humidity)
    {
        Temperature = temperature;
        Illumination = illumination;
        Noise = noise;
        Humidity = humidity;
    }

    /// <summary>
    /// Создаёт запись показателей условий труда.
    /// </summary>
    public static WorkplaceConditions Create(double temperature, double illumination, double noise, double humidity)
    {
        if (illumination < 0)
            throw new ArgumentOutOfRangeException(nameof(illumination), "Освещённость не может быть отрицательной.");

        if (noise < 0)
            throw new ArgumentOutOfRangeException(nameof(noise), "Уровень шума не может быть отрицательным.");

        if (humidity < 0 || humidity > 100)
            throw new ArgumentOutOfRangeException(nameof(humidity), "Влажность должна быть от 0% до 100%.");

        return new WorkplaceConditions(
            Math.Round(temperature, 1),
            Math.Round(illumination, 1),
            Math.Round(noise, 1),
            Math.Round(humidity, 1));
    }

    /// <summary>
    /// Проверяет все показатели на соответствие нормативам и возвращает список нарушений.
    /// </summary>
    /// <param name="norms">Нормативные значения для рабочего места.</param>
    /// <returns>Список описаний нарушений. Пустой список — нарушений нет.</returns>
    public IReadOnlyList<string> CheckViolations(WorkplaceNorms norms)
    {
        var violations = new List<string>();

        if (Temperature < norms.MinTemperature || Temperature > norms.MaxTemperature)
        {
            violations.Add(
                $"Температура ({Temperature}°C) вне нормы ({norms.MinTemperature}–{norms.MaxTemperature}°C)");
        }

        if (Illumination < norms.MinIllumination)
        {
            violations.Add(
                $"Освещённость ({Illumination} лк) ниже нормы (≥{norms.MinIllumination} лк)");
        }

        if (Noise > norms.MaxNoise)
        {
            violations.Add(
                $"Шум ({Noise} дБ) выше нормы (≤{norms.MaxNoise} дБ)");
        }

        if (Humidity < norms.MinHumidity || Humidity > norms.MaxHumidity)
        {
            violations.Add(
                $"Влажность ({Humidity}%) вне нормы ({norms.MinHumidity}–{norms.MaxHumidity}%)");
        }

        return violations;
    }

    /// <summary>
    /// Есть ли хотя бы одно нарушение при заданных нормативах.
    /// </summary>
    public bool HasViolations(WorkplaceNorms norms)
        => CheckViolations(norms).Count > 0;

    public override string ToString()
        => $"Температура: {Temperature}°C, Освещённость: {Illumination} лк, " +
           $"Шум: {Noise} дБ, Влажность: {Humidity}%";
}

/// <summary>
/// Value Object для нормативных значений условий труда.
/// </summary>
public record WorkplaceNorms
{
    public double MinTemperature { get; }
    public double MaxTemperature { get; }
    public double MinIllumination { get; }
    public double MaxNoise { get; }
    public double MinHumidity { get; }
    public double MaxHumidity { get; }

    private WorkplaceNorms(
        double minTemperature,
        double maxTemperature,
        double minIllumination,
        double maxNoise,
        double minHumidity,
        double maxHumidity)
    {
        MinTemperature = minTemperature;
        MaxTemperature = maxTemperature;
        MinIllumination = minIllumination;
        MaxNoise = maxNoise;
        MinHumidity = minHumidity;
        MaxHumidity = maxHumidity;
    }

    /// <summary>
    /// Создаёт набор нормативов.
    /// </summary>
    public static WorkplaceNorms Create(
        double minTemperature,
        double maxTemperature,
        double minIllumination,
        double maxNoise,
        double minHumidity,
        double maxHumidity)
    {
        if (minTemperature > maxTemperature)
            throw new ArgumentException("Минимальная температура не может превышать максимальную.");

        if (minIllumination < 0)
            throw new ArgumentOutOfRangeException(nameof(minIllumination));

        if (maxNoise < 0)
            throw new ArgumentOutOfRangeException(nameof(maxNoise));

        if (minHumidity < 0 || maxHumidity > 100 || minHumidity > maxHumidity)
            throw new ArgumentException("Некорректный диапазон влажности.");

        return new WorkplaceNorms(minTemperature, maxTemperature, minIllumination, maxNoise, minHumidity, maxHumidity);
    }

    /// <summary>
    /// Стандартные нормы для офисных помещений (согласно СанПиН РБ).
    /// </summary>
    public static WorkplaceNorms OfficeDefaults()
        => new(18.0, 25.0, 300.0, 65.0, 30.0, 60.0);

    /// <summary>
    /// Стандартные нормы для производственных помещений.
    /// </summary>
    public static WorkplaceNorms ProductionDefaults()
        => new(16.0, 27.0, 200.0, 80.0, 25.0, 75.0);

    /// <summary>
    /// Стандартные нормы для складских помещений.
    /// </summary>
    public static WorkplaceNorms WarehouseDefaults()
        => new(12.0, 28.0, 100.0, 85.0, 20.0, 80.0);

    public override string ToString()
        => $"Температура: {MinTemperature}–{MaxTemperature}°C, " +
           $"Освещённость: ≥{MinIllumination} лк, Шум: ≤{MaxNoise} дБ, " +
           $"Влажность: {MinHumidity}–{MaxHumidity}%";
}
