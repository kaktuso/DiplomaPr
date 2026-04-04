namespace Diploma1.Application.Validators;

/// <summary>
/// Ручной валидатор для отправки справки (сертификата).
/// </summary>
public sealed class CertificateSubmitValidator
{
    private const int MaxTitleLength = 200;
    private const int MaxCommentLength = 1000;
    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 МБ

    public static readonly IReadOnlyList<string> AllowedContentTypes = new[]
    {
        "application/pdf",
        "image/jpeg",
        "image/png",
        "image/webp",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
    };

    public ValidationResult Validate(
        string? employeeUserName,
        string? employeeEmail,
        string? title,
        string? comment,
        DateTime? expiryDate,
        string? fileName,
        string? contentType,
        byte[]? fileContent)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNotEmpty(result, employeeUserName, "EmployeeUserName", "Имя пользователя");
        ValidationHelper.RequireValidEmail(result, employeeEmail, "EmployeeEmail", "Email сотрудника");

        ValidationHelper.RequireNotEmpty(result, title, "Title", "Название справки");
        ValidationHelper.RequireMaxLength(result, title, MaxTitleLength, "Title", "Название справки");
        ValidationHelper.RequireMinLength(result, title, 3, "Title", "Название справки");

        ValidationHelper.RequireMaxLength(result, comment, MaxCommentLength, "Comment", "Комментарий");

        if (expiryDate.HasValue)
        {
            if (expiryDate.Value.Date < DateTime.Today)
                result.AddError("ExpiryDate", "Дата истечения справки не может быть в прошлом.");

            if (expiryDate.Value.Date > DateTime.Today.AddYears(10))
                result.AddError("ExpiryDate", "Дата истечения справки не может быть более чем через 10 лет.");
        }

        if (fileContent is null || fileContent.Length == 0)
        {
            result.AddError("FileContent", "Файл справки обязателен.");
        }
        else
        {
            ValidationHelper.RequireMaxFileSize(result, fileContent.Length, MaxFileSizeBytes, "FileContent", "Файл справки");
        }

        ValidationHelper.RequireNotEmpty(result, fileName, "FileName", "Имя файла");
        ValidationHelper.RequireAllowedContentType(result, contentType, AllowedContentTypes, "ContentType", "Тип файла");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для подтверждения справки.
/// </summary>
public sealed class CertificateApproveValidator
{
    public ValidationResult Validate(Guid certificateId)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, certificateId, "CertificateId", "Идентификатор справки");

        return result;
    }
}

/// <summary>
/// Ручной валидатор для удаления справки.
/// </summary>
public sealed class CertificateDeleteValidator
{
    public ValidationResult Validate(Guid certificateId, string? currentUserEmail, bool canDeleteAny)
    {
        var result = new ValidationResult();

        ValidationHelper.RequireNonEmptyGuid(result, certificateId, "CertificateId", "Идентификатор справки");

        if (!canDeleteAny)
        {
            ValidationHelper.RequireNotEmpty(result, currentUserEmail, "CurrentUserEmail", "Email текущего пользователя");
        }

        return result;
    }
}
