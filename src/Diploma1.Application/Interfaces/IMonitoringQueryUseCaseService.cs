using Diploma1.Application.DTO;

namespace Diploma1.Application.Interfaces;

public interface IMonitoringQueryUseCaseService
{
    Task<IReadOnlyList<MonitoringRowDto>> GetRowsAsync();
}
