using Diploma1.Application.DTO;

namespace Diploma1.Application.Interfaces;

public interface IQuestionStoreService
{
    IReadOnlyList<QuestionDto> GetAll();
    QuestionDto? Get(Guid id);
    void Add(QuestionDto dto);
    bool Update(QuestionDto dto);
    bool Delete(Guid id);
}
