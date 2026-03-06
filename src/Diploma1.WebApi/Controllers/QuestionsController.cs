using Microsoft.AspNetCore.Mvc;
using Diploma1.Application.DTO;

namespace Diploma1.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController : ControllerBase
{
    private static List<QuestionDto> _questions = new();

    [HttpGet]
    public IActionResult GetAll() => Ok(_questions);

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var question = _questions.FirstOrDefault(q => q.Id == id);
        return question == null ? NotFound() : Ok(question);
    }

    [HttpPost]
    public IActionResult Create([FromBody] QuestionDto dto)
    {
        dto.Id = Guid.NewGuid();
        dto.CreatedAt = DateTime.Now;
        _questions.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, [FromBody] QuestionDto dto)
    {
        var existing = _questions.FirstOrDefault(q => q.Id == id);
        if (existing == null) return NotFound();
        existing.Text = dto.Text;
        existing.CorrectAnswer = dto.CorrectAnswer;
        existing.Option1 = dto.Option1;
        existing.Option2 = dto.Option2;
        existing.Option3 = dto.Option3;
        existing.Option4 = dto.Option4;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var question = _questions.FirstOrDefault(q => q.Id == id);
        if (question == null) return NotFound();
        _questions.Remove(question);
        return NoContent();
    }
}

public class QuestionDto
{
    public Guid Id { get; set; }
    public string Text { get; set; } = "";
    public string CorrectAnswer { get; set; } = "";
    public string? Option1 { get; set; }
    public string? Option2 { get; set; }
    public string? Option3 { get; set; }
    public string? Option4 { get; set; }
    public DateTime CreatedAt { get; set; }
}
