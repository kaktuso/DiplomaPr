using Diploma1.Application.Common;
using Diploma1.Application.DTO;

namespace Diploma1.Application.Interfaces;

public interface IQuestionUseCaseService
{
    IReadOnlyList<QuestionDto> GetQuestionsForManagement();
    QuestionDto? GetById(Guid id);
    UseCaseResult Create(string text, string correctAnswer, string? option1, string? option2, string? option3, string? option4);
    UseCaseResult Update(Guid id, string text, string correctAnswer, string? option1, string? option2, string? option3, string? option4);
    UseCaseResult Delete(Guid id);
    IReadOnlyList<QuestionDto> GenerateRandomTest(int count);
    (int Correct, int Total) CalculateResult(IReadOnlyList<QuestionDto> questions, IReadOnlyList<string> answers);
}
