namespace Diploma1.Application.Validators;

/// <summary>
/// Ручной валидатор для загрузки нормативного документа.
/// </summary>
public sealed class DocumentUploadValidator
{
    private const int MaxTitleLength = 200;
    private const long MaxFileSizeBytes = 20 * 1024 * 1024; // 20 МБ

    public static readonly IReadOnlyList<string> AllowedContentTypes = new[]
    {
        "application/pdf"
    };

    public ValidationResult Validate(string? title, string? fileName, string? contentType, byte[]? content)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireMaxLength(result, title, MaxTitleLength, "Title", "Название документа");

        if (!string.IsNullOrWhiteSpace(title))
            ValidationHelper.RequireMinLength(result, title, 3, "Title", "Название документа");

        ValidationHelper.RequireNotEmpty(result, fileName, "FileName", "Имя файла");

        if (content is null || content.Length == 0)
        {
            result.AddError("Content", "Файл документа обязателен.");
        }
        else
        {
            ValidationHelper.RequireMaxFileSize(result, content.Length, MaxFileSizeBytes, "Content", "Файл документа");
        }

        ValidationHelper.RequireAllowedContentType(result, contentType, AllowedContentTypes, "ContentType", "Тип файла");

        // Дополнительная проверка PDF-сигнатуры
        if (content is not null && content.Length >= 4)
        {
            var header = System.Text.Encoding.ASCII.GetString(content, 0, 4);
            if (header != "%PDF")
                result.AddError("Content", "Файл не является валидным PDF-документом (некорректная сигнатура).");
        }

        return result;
    }
}

/// <summary>
/// Ручной валидатор для удаления нормативного документа.
/// </summary>
public sealed class DocumentDeleteValidator
{
    public ValidationResult Validate(Guid documentId)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, documentId, "DocumentId", "Идентификатор документа");

        return result;
    }
}
