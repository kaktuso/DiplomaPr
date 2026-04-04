using Diploma1.Application.Mappers;
using Diploma1.Application.StoreModels;

namespace Diploma1.UnitTests.Application.Mappers;

/// <summary>
/// Тесты для BriefingMapper.
/// </summary>
public class BriefingMapperTests
{
    [Fact]
    public void ToReportData_ShouldMapAllFields()
    {
        var item = new BriefingItem
        {
            Id = Guid.NewGuid(),
            Title = "Вводный инструктаж",
            Department = "ИТ",
            Date = new DateTime(2025, 6, 1),
            Instructor = "Иванов И.И.",
            CompletedAt = new DateTime(2025, 6, 2),
            CompletedBy = "Петров П.П."
        };

        var result = BriefingMapper.ToReportData(item);

        Assert.Equal(item.Title, result.Title);
        Assert.Equal(item.Department, result.Department);
        Assert.Equal(item.Date, result.Date);
        Assert.Equal(item.Instructor, result.Instructor);
        Assert.Equal(item.CompletedAt, result.CompletedAt);
        Assert.Equal(item.CompletedBy, result.CompletedBy);
    }

    [Fact]
    public void ToReportDataList_ShouldMapAllItems()
    {
        var items = new List<BriefingItem>
        {
            new() { Title = "Первый", Department = "A", Date = DateTime.Today, Instructor = "X" },
            new() { Title = "Второй", Department = "B", Date = DateTime.Today, Instructor = "Y" }
        };

        var result = BriefingMapper.ToReportDataList(items);

        Assert.Equal(2, result.Count);
        Assert.Equal("Первый", result[0].Title);
        Assert.Equal("Второй", result[1].Title);
    }

    [Fact]
    public void CreateFromAssignment_ShouldPopulateAllFields()
    {
        var result = BriefingMapper.CreateFromAssignment(
            "Вводный инструктаж",
            "Вводный",
            "ИТ",
            new DateTime(2025, 6, 1),
            "Иванов И.И.",
            "ivanov@test.com");

        Assert.Equal("Вводный инструктаж", result.Title);
        Assert.Equal("Вводный", result.BriefingType);
        Assert.Equal("ИТ", result.Department);
        Assert.Equal("Иванов И.И.", result.Instructor);
        Assert.Equal("ivanov@test.com", result.InstructorEmail);
        Assert.False(result.IsCompleted);
        Assert.Null(result.CompletedAt);
        Assert.NotEqual(Guid.Empty, result.Id);
    }

    [Theory]
    [InlineData("Вводный")]
    [InlineData("Первичный")]
    [InlineData("Повторный")]
    [InlineData("Целевой")]
    [InlineData("Внеплановый")]
    [InlineData("Unknown")]
    public void CreateDefaultChecklist_ShouldReturnNonEmptyList(string briefingType)
    {
        var checklist = BriefingMapper.CreateDefaultChecklist(briefingType);

        Assert.NotNull(checklist);
        Assert.NotEmpty(checklist);
    }
}
