using Diploma1.Application.Common;

namespace Diploma1.Application.Interfaces;

public interface IDocumentUseCaseService
{
    Task<UseCaseResult> UploadAsync(string? title, string fileName, string contentType, byte[] content);
    UseCaseResult Delete(Guid id);
}
