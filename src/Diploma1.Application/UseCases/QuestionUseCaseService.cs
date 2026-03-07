using Diploma1.Application.Common;
using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

namespace Diploma1.Application.UseCases;

public class QuestionUseCaseService : IQuestionUseCaseService
{
    private readonly IQuestionStoreService _store;

    public QuestionUseCaseService(IQuestionStoreService store)
    {
        _store = store;
    }

    public IReadOnlyList<QuestionDto> GetQuestionsForManagement()
        => _store.GetAll().OrderByDescending(x => x.CreatedAt).ToList();

    public QuestionDto? GetById(Guid id) => _store.Get(id);

    public UseCaseResult Create(string text, string correctAnswer, string? option1, string? option2, string? option3, string? option4)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(correctAnswer))
            return UseCaseResult.Fail("Заполните текст вопроса и правильный ответ.");

        _store.Add(new QuestionDto
        {
            Id = Guid.NewGuid(),
            Text = text,
            CorrectAnswer = correctAnswer,
            Option1 = option1,
            Option2 = option2,
            Option3 = option3,
            Option4 = option4,
            CreatedAt = DateTime.UtcNow
        });

        return UseCaseResult.Success();
    }

    public UseCaseResult Update(Guid id, string text, string correctAnswer, string? option1, string? option2, string? option3, string? option4)
    {
        if (id == Guid.Empty)
            return UseCaseResult.Fail("Идентификатор вопроса не задан.");

        var ok = _store.Update(new QuestionDto
        {
            Id = id,
            Text = text,
            CorrectAnswer = correctAnswer,
            Option1 = option1,
            Option2 = option2,
            Option3 = option3,
            Option4 = option4
        });

        return ok ? UseCaseResult.Success() : UseCaseResult.Fail("Вопрос не найден.");
    }

    public UseCaseResult Delete(Guid id)
    {
        return _store.Delete(id)
            ? UseCaseResult.Success()
            : UseCaseResult.Fail("Вопрос не найден.");
    }

    public IReadOnlyList<QuestionDto> GenerateRandomTest(int count)
    {
        var rnd = new Random();
        return _store.GetAll().OrderBy(_ => rnd.Next()).Take(Math.Max(1, count)).ToList();
    }

    public (int Correct, int Total) CalculateResult(IReadOnlyList<QuestionDto> questions, IReadOnlyList<string> answers)
    {
        int correct = 0;
        for (int i = 0; i < questions.Count && i < answers.Count; i++)
        {
            if (answers[i]?.Trim().Equals(questions[i].CorrectAnswer, StringComparison.OrdinalIgnoreCase) == true)
                correct++;
        }

        return (correct, questions.Count);
    }
}
