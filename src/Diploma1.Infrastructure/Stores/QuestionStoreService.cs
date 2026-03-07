using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;

namespace Diploma1.Infrastructure.Stores;

public class QuestionStoreService : IQuestionStoreService
{
    private readonly List<QuestionDto> _questions = new();

    public QuestionStoreService()
    {
        for (var i = 1; i <= 200; i++)
        {
            _questions.Add(new QuestionDto
            {
                Id = Guid.NewGuid(),
                Text = $"Вопрос по охране труда №{i}",
                CorrectAnswer = "A",
                Option1 = "A",
                Option2 = "B",
                Option3 = "C",
                Option4 = "D",
                CreatedAt = DateTime.UtcNow
            });
        }
    }

    public IReadOnlyList<QuestionDto> GetAll() => _questions;

    public QuestionDto? Get(Guid id) => _questions.FirstOrDefault(x => x.Id == id);

    public void Add(QuestionDto dto)
    {
        dto.Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;
        dto.CreatedAt = dto.CreatedAt == default ? DateTime.UtcNow : dto.CreatedAt;
        _questions.Add(dto);
    }

    public bool Update(QuestionDto dto)
    {
        var existing = Get(dto.Id);
        if (existing is null) return false;
        existing.Text = dto.Text;
        existing.CorrectAnswer = dto.CorrectAnswer;
        existing.Option1 = dto.Option1;
        existing.Option2 = dto.Option2;
        existing.Option3 = dto.Option3;
        existing.Option4 = dto.Option4;
        return true;
    }

    public bool Delete(Guid id)
    {
        var existing = Get(id);
        if (existing is null) return false;
        _questions.Remove(existing);
        return true;
    }
}
