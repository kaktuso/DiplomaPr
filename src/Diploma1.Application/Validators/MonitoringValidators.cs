namespace Diploma1.Application.Validators;

/// <summary>
/// Ручной валидатор для создания записи мониторинга условий труда.
/// </summary>
public sealed class MonitoringRecordCreateValidator
{
    /// <summary>
    /// Допустимый диапазон температуры (°C).
    /// </summary>
    private const double MinTemperature = -60.0;
    private const double MaxTemperature = 80.0;

    /// <summary>
    /// Допустимый диапазон освещённости (лк).
    /// </summary>
    private const double MinIllumination = 0.0;
    private const double MaxIllumination = 10000.0;

    /// <summary>
    /// Допустимый диапазон шума (дБ).
    /// </summary>
    private const double MinNoise = 0.0;
    private const double MaxNoise = 200.0;

    /// <summary>
    /// Допустимый диапазон влажности (%).
    /// </summary>
    private const double MinHumidity = 0.0;
    private const double MaxHumidity = 100.0;

    /// <summary>
    /// Максимальная длина описания вредных факторов.
    /// </summary>
    private const int MaxHazardFactorsLength = 500;

    public ValidationResult Validate(
        double temperature,
        double illumination,
        double noise,
        double humidity,
        string? hazardFactors,
        double minTemp,
        double maxTemp,
        double minIllum,
        double maxNoise,
        double minHumidity,
        double maxHumidity)
    {
        var result = new ValidationResult();

        // Проверка абсолютных допустимых диапазонов (физические ограничения)
        ValidationHelper.RequireRange(result, temperature, MinTemperature, MaxTemperature,
            "Temperature", "Температура");

        ValidationHelper.RequireRange(result, illumination, MinIllumination, MaxIllumination,
            "Illumination", "Освещённость");

        ValidationHelper.RequireRange(result, noise, MinNoise, MaxNoise,
            "Noise", "Шум");

        ValidationHelper.RequireRange(result, humidity, MinHumidity, MaxHumidity,
            "Humidity", "Влажность");

        // Проверка нормативных границ (введённых пользователем)
        if (minTemp > maxTemp)
            result.AddError("MinTemp",
                $"Минимальная нормативная температура ({minTemp}) не может быть больше максимальной ({maxTemp}).");

        if (minTemp < MinTemperature || maxTemp > MaxTemperature)
            result.AddError("TempNorms",
                $"Нормативные границы температуры должны быть в диапазоне {MinTemperature}–{MaxTemperature}°C.");

        if (minIllum < MinIllumination)
            result.AddError("MinIllum",
                $"Минимальная нормативная освещённость ({minIllum}) не может быть отрицательной.");

        if (maxNoise < MinNoise || maxNoise > MaxNoise)
            result.AddError("MaxNoise",
                $"Максимальный нормативный шум должен быть в диапазоне {MinNoise}–{MaxNoise} дБ.");

        if (minHumidity > maxHumidity)
            result.AddError("MinHumidity",
                $"Минимальная нормативная влажность ({minHumidity}) не может быть больше максимальной ({maxHumidity}).");

        if (minHumidity < MinHumidity || maxHumidity > MaxHumidity)
            result.AddError("HumidityNorms",
                $"Нормативные границы влажности должны быть в диапазоне {MinHumidity}–{MaxHumidity}%.");

        // Проверка вредных факторов
        ValidationHelper.RequireMaxLength(result, hazardFactors, MaxHazardFactorsLength,
            "HazardFactors", "Вредные факторы");

        return result;
    }
}
