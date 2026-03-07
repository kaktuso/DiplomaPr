using Diploma1.Application.DTO;

namespace Diploma1.Application.Interfaces;

public interface IAttestationQueryUseCaseService
{
    Task<IReadOnlyList<AttestationIndexRowDto>> GetAttestationsAsync(string? statusFilter);
    Task<IReadOnlyList<AttestationResultRowDto>> GetLatestResultsAsync();
}
