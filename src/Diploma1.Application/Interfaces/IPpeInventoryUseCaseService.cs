using Diploma1.Application.Common;

namespace Diploma1.Application.Interfaces;

public interface IPpeInventoryUseCaseService
{
    Task<UseCaseResult> CreateAsync(string inventoryType, string department, Guid responsibleId, DateTime inventoryDate);
    Task<UseCaseResult> CompleteAsync(Guid id, string currentUserEmail, string currentUserName, bool isAdmin);
    Task<UseCaseResult> UpdateProgressAsync(Guid id, IReadOnlyList<bool> states, int totalItems, int defectiveItems, string conclusion, string currentUserEmail, bool isAdmin);
    Task<UseCaseResult> ConfirmParticipationAsync(Guid id, string userName, string email);
    UseCaseResult Delete(Guid id, string currentUserEmail, bool isAdmin);
}
