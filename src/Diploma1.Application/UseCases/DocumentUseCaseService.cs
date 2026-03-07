using Diploma1.Application.Common;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;

namespace Diploma1.Application.UseCases;

public class DocumentUseCaseService : IDocumentUseCaseService
{
    private readonly IDocumentStoreService _store;

    public DocumentUseCaseService(IDocumentStoreService store)
    {
        _store = store;
    }

    public Task<UseCaseResult> UploadAsync(string? title, string fileName, string contentType, byte[] content)
    {
        if (content.Length == 0)
            return Task.FromResult(UseCaseResult.Fail("Файл пустой."));

        if (!string.Equals(contentType, "application/pdf", StringComparison.OrdinalIgnoreCase))
            return Task.FromResult(UseCaseResult.Fail("Допускаются только PDF-файлы."));

        _store.Add(new RegulatoryDocumentItem
        {
            Title = string.IsNullOrWhiteSpace(title) ? fileName : title,
            FileName = fileName,
            ContentType = contentType,
            Content = content
        });

        return Task.FromResult(UseCaseResult.Success());
    }

    public UseCaseResult Delete(Guid id)
    {
        return _store.Delete(id)
            ? UseCaseResult.Success()
            : UseCaseResult.Fail("Документ не найден.");
    }
}
