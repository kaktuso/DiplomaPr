namespace Diploma1.Application.Validators;

/// <summary>
/// Ручной валидатор для создания вопроса тестирования.
/// </summary>
public sealed class QuestionCreateValidator
{
    private const int MaxTextLength = 500;
    private const int MaxAnswerLength = 200;
    private const int MinTextLength = 5;
    private const int MinAnswerLength = 1;

    public ValidationResult Validate(
        string? text,
        string? correctAnswer,
        string? option1,
        string? option2,
        string? option3,
        string? option4)
    {
        var result = new ValidationResult();

        // Текст вопроса
        ValidationHelper.RequireNotEmpty(result, text, "Text", "Текст вопроса");
        ValidationHelper.RequireMinLength(result, text, MinTextLength, "Text", "Текст вопроса");
        ValidationHelper.RequireMaxLength(result, text, MaxTextLength, "Text", "Текст вопроса");

        // Правильный ответ
        ValidationHelper.RequireNotEmpty(result, correctAnswer, "CorrectAnswer", "Правильный ответ");
        ValidationHelper.RequireMinLength(result, correctAnswer, MinAnswerLength, "CorrectAnswer", "Правильный ответ");
        ValidationHelper.RequireMaxLength(result, correctAnswer, MaxAnswerLength, "CorrectAnswer", "Правильный ответ");

        // Варианты ответов (все опциональные, но если заданы — проверяем длину)
        ValidateOption(result, option1, "Option1", "Вариант ответа 1");
        ValidateOption(result, option2, "Option2", "Вариант ответа 2");
        ValidateOption(result, option3, "Option3", "Вариант ответа 3");
        ValidateOption(result, option4, "Option4", "Вариант ответа 4");

        // Правильный ответ должен совпадать с одним из вариантов
        if (!string.IsNullOrWhiteSpace(correctAnswer))
        {
            var allOptions = new[] { option1, option2, option3, option4 }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            if (allOptions.Count > 0 && !allOptions.Any(o =>
                    string.Equals(o!.Trim(), correctAnswer.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                result.AddError("CorrectAnswer",
                    "Правильный ответ должен совпадать с одним из указанных вариантов.");
            }
        }

        // Проверка дубликатов вариантов
        var nonEmptyOptions = new[] { option1, option2, option3, option4 }
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!.Trim().ToLowerInvariant())
            .ToList();

        var duplicates = nonEmptyOptions
            .GroupBy(x => x)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicates.Count > 0)
            result.AddError("Options", $"Обнаружены дублирующиеся варианты ответов: {string.Join(", ", duplicates)}.");

        return result;
    }

    private static void ValidateOption(ValidationResult result, string? option, string fieldName, string displayName)
    {
        if (!string.IsNullOrWhiteSpace(option))
        {
            ValidationHelper.RequireMaxLength(result, option, MaxAnswerLength, fieldName, displayName);
        }
    }
}

/// <summary>
/// Ручной валидатор для обновления вопроса тестирования.
/// </summary>
public sealed class QuestionUpdateValidator
{
    private readonly QuestionCreateValidator _createValidator = new();

    public ValidationResult Validate(
        Guid questionId,
        string? text,
        string? correctAnswer,
        string? option1,
        string? option2,
        string? option3,
        string? option4)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, questionId, "QuestionId", "Идентификатор вопроса");

        var createResult = _createValidator.Validate(text, correctAnswer, option1, option2, option3, option4);
        result.Merge(createResult);

        return result;
    }
}

/// <summary>
/// Ручной валидатор для удаления вопроса.
/// </summary>
public sealed class QuestionDeleteValidator
{
    public ValidationResult Validate(Guid questionId)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, questionId, "QuestionId", "Идентификатор вопроса");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для генерации случайного теста.
/// </summary>
public sealed class TestGenerationValidator
{
    private const int MinQuestionCount = 1;
    private const int MaxQuestionCount = 100;

    public ValidationResult Validate(int questionCount)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireRange(result, questionCount, MinQuestionCount, MaxQuestionCount,
            "QuestionCount", "Количество вопросов");

        return result;
    }
}
