using Diploma1.Application.Common;

namespace Diploma1.Application.Interfaces;

public interface IBriefingUseCaseService
{
    Task<UseCaseResult> AssignAsync(string title, string briefingType, string department, DateTime date, Guid instructorId);
    Task<UseCaseResult> CompleteAsync(Guid id, string currentUserEmail, string currentUserName, bool isAdmin);
    Task<UseCaseResult> UpdateChecklistAsync(Guid id, IReadOnlyList<bool> states, string currentUserEmail, bool isAdmin);
    Task<UseCaseResult> ConfirmParticipationAsync(Guid id, string userName, string email);
}
