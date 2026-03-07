using Diploma1.Application.Common;

namespace Diploma1.Application.Interfaces;

public interface IMonitoringUseCaseService
{
    Task<UseCaseResult> CreateRecordAsync(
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
        double maxHumidity,
        string? currentUserEmail);
}
