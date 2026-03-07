using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Diploma1.Infrastructure.Stores;

public class QuestionStoreService : IQuestionStoreService
{
    private readonly AppDbContext _context;
    private readonly IDataChangeNotifier _notifier;

    public QuestionStoreService(AppDbContext context, IDataChangeNotifier notifier)
    {
        _context = context;
        _notifier = notifier;

        if (!_context.Questions.Any())
        {
            for (var i = 1; i <= 200; i++)
            {
                _context.Questions.Add(new Diploma1.Domain.Entities.Question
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

            _context.SaveChanges();
            _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        }
    }

    public IReadOnlyList<QuestionDto> GetAll() => _context.Questions
        .AsNoTracking()
        .Select(x => new QuestionDto
        {
            Id = x.Id,
            Text = x.Text,
            CorrectAnswer = x.CorrectAnswer,
            Option1 = x.Option1,
            Option2 = x.Option2,
            Option3 = x.Option3,
            Option4 = x.Option4,
            CreatedAt = x.CreatedAt
        })
        .ToList();

    public QuestionDto? Get(Guid id) => _context.Questions
        .AsNoTracking()
        .Where(x => x.Id == id)
        .Select(x => new QuestionDto
        {
            Id = x.Id,
            Text = x.Text,
            CorrectAnswer = x.CorrectAnswer,
            Option1 = x.Option1,
            Option2 = x.Option2,
            Option3 = x.Option3,
            Option4 = x.Option4,
            CreatedAt = x.CreatedAt
        })
        .FirstOrDefault();

    public void Add(QuestionDto dto)
    {
        dto.Id = dto.Id == Guid.Empty ? Guid.NewGuid() : dto.Id;
        dto.CreatedAt = dto.CreatedAt == default ? DateTime.UtcNow : dto.CreatedAt;
        _context.Questions.Add(new Diploma1.Domain.Entities.Question
        {
            Id = dto.Id,
            Text = dto.Text,
            CorrectAnswer = dto.CorrectAnswer,
            Option1 = dto.Option1,
            Option2 = dto.Option2,
            Option3 = dto.Option3,
            Option4 = dto.Option4,
            CreatedAt = dto.CreatedAt
        });
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
    }

    public bool Update(QuestionDto dto)
    {
        var existing = _context.Questions.FirstOrDefault(x => x.Id == dto.Id);
        if (existing is null) return false;
        existing.Text = dto.Text;
        existing.CorrectAnswer = dto.CorrectAnswer;
        existing.Option1 = dto.Option1;
        existing.Option2 = dto.Option2;
        existing.Option3 = dto.Option3;
        existing.Option4 = dto.Option4;
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }

    public bool Delete(Guid id)
    {
        var existing = _context.Questions.FirstOrDefault(x => x.Id == id);
        if (existing is null) return false;
        _context.Questions.Remove(existing);
        _context.SaveChanges();
        _notifier.NotifyDataChangedAsync().GetAwaiter().GetResult();
        return true;
    }
}
