using Diploma1.Domain.ValueObjects;

namespace Diploma1.UnitTests.Domain.ValueObjects;

/// <summary>
/// Тесты для Value Object DateRange.
/// </summary>
public class DateRangeTests
{
    [Fact]
    public void Create_ValidRange_ShouldReturnDateRange()
    {
        var start = new DateTime(2025, 1, 1);
        var end = new DateTime(2025, 12, 31);

        var range = DateRange.Create(start, end);

        Assert.Equal(start, range.Start);
        Assert.Equal(end, range.End);
    }

    [Fact]
    public void Create_StartAfterEnd_ShouldThrow()
    {
        var start = new DateTime(2025, 12, 31);
        var end = new DateTime(2025, 1, 1);

        Assert.Throws<ArgumentException>(() => DateRange.Create(start, end));
    }

    [Fact]
    public void TryCreate_ValidRange_ShouldReturnTrue()
    {
        var success = DateRange.TryCreate(DateTime.Today, DateTime.Today.AddDays(30), out var result);

        Assert.True(success);
        Assert.NotNull(result);
    }

    [Fact]
    public void TryCreate_InvalidRange_ShouldReturnFalse()
    {
        var success = DateRange.TryCreate(DateTime.Today.AddDays(30), DateTime.Today, out var result);

        Assert.False(success);
        Assert.Null(result);
    }

    [Fact]
    public void SingleDay_ShouldHaveSameStartAndEnd()
    {
        var date = new DateTime(2025, 6, 15);
        var range = DateRange.SingleDay(date);

        Assert.Equal(date.Date, range.Start);
        Assert.Equal(date.Date, range.End);
        Assert.Equal(1, range.DurationInDays);
    }

    [Fact]
    public void CurrentMonth_ShouldCoverEntireMonth()
    {
        var range = DateRange.CurrentMonth();
        var today = DateTime.Today;

        Assert.Equal(1, range.Start.Day);
        Assert.Equal(today.Month, range.Start.Month);
        Assert.Equal(today.Year, range.Start.Year);
        Assert.True(range.End.Day >= 28);
    }

    [Fact]
    public void CurrentYear_ShouldCoverEntireYear()
    {
        var range = DateRange.CurrentYear();
        var year = DateTime.Today.Year;

        Assert.Equal(new DateTime(year, 1, 1), range.Start);
        Assert.Equal(new DateTime(year, 12, 31), range.End);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(30)]
    [InlineData(365)]
    public void LastDays_ShouldReturnCorrectRange(int days)
    {
        var range = DateRange.LastDays(days);

        Assert.Equal(DateTime.Today.AddDays(-days), range.Start);
        Assert.Equal(DateTime.Today, range.End);
    }

    [Fact]
    public void LastDays_ZeroOrNegative_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DateRange.LastDays(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => DateRange.LastDays(-1));
    }

    [Fact]
    public void Contains_DateInRange_ShouldReturnTrue()
    {
        var range = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31));

        Assert.True(range.Contains(new DateTime(2025, 6, 15)));
        Assert.True(range.Contains(new DateTime(2025, 1, 1)));
        Assert.True(range.Contains(new DateTime(2025, 12, 31)));
    }

    [Fact]
    public void Contains_DateOutOfRange_ShouldReturnFalse()
    {
        var range = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31));

        Assert.False(range.Contains(new DateTime(2024, 12, 31)));
        Assert.False(range.Contains(new DateTime(2026, 1, 1)));
    }

    [Fact]
    public void Overlaps_OverlappingRanges_ShouldReturnTrue()
    {
        var range1 = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 6, 30));
        var range2 = DateRange.Create(new DateTime(2025, 3, 1), new DateTime(2025, 9, 30));

        Assert.True(range1.Overlaps(range2));
        Assert.True(range2.Overlaps(range1));
    }

    [Fact]
    public void Overlaps_NonOverlappingRanges_ShouldReturnFalse()
    {
        var range1 = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 3, 31));
        var range2 = DateRange.Create(new DateTime(2025, 5, 1), new DateTime(2025, 9, 30));

        Assert.False(range1.Overlaps(range2));
    }

    [Fact]
    public void Intersect_OverlappingRanges_ShouldReturnIntersection()
    {
        var range1 = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 6, 30));
        var range2 = DateRange.Create(new DateTime(2025, 3, 1), new DateTime(2025, 9, 30));

        var intersection = range1.Intersect(range2);

        Assert.NotNull(intersection);
        Assert.Equal(new DateTime(2025, 3, 1), intersection!.Start);
        Assert.Equal(new DateTime(2025, 6, 30), intersection.End);
    }

    [Fact]
    public void Intersect_NonOverlapping_ShouldReturnNull()
    {
        var range1 = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 3, 31));
        var range2 = DateRange.Create(new DateTime(2025, 5, 1), new DateTime(2025, 9, 30));

        Assert.Null(range1.Intersect(range2));
    }

    [Fact]
    public void Union_ShouldReturnCoveringRange()
    {
        var range1 = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 6, 30));
        var range2 = DateRange.Create(new DateTime(2025, 3, 1), new DateTime(2025, 12, 31));

        var union = range1.Union(range2);

        Assert.Equal(new DateTime(2025, 1, 1), union.Start);
        Assert.Equal(new DateTime(2025, 12, 31), union.End);
    }

    [Fact]
    public void DurationInDays_ShouldReturnInclusiveCount()
    {
        var range = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 1, 10));

        Assert.Equal(10, range.DurationInDays);
    }

    [Fact]
    public void EnumerateDays_ShouldReturnAllDays()
    {
        var range = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 1, 5));

        var days = range.EnumerateDays().ToList();

        Assert.Equal(5, days.Count);
        Assert.Equal(new DateTime(2025, 1, 1), days[0]);
        Assert.Equal(new DateTime(2025, 1, 5), days[4]);
    }

    [Fact]
    public void ToString_SingleDay_ShouldShowOneDate()
    {
        var range = DateRange.SingleDay(new DateTime(2025, 6, 15));

        Assert.Equal("15.06.2025", range.ToString());
    }

    [Fact]
    public void ToString_Range_ShouldShowBothDates()
    {
        var range = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31));

        Assert.Contains("01.01.2025", range.ToString());
        Assert.Contains("31.12.2025", range.ToString());
    }

    [Fact]
    public void Equality_SameRanges_ShouldBeEqual()
    {
        var range1 = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31));
        var range2 = DateRange.Create(new DateTime(2025, 1, 1), new DateTime(2025, 12, 31));

        Assert.Equal(range1, range2);
    }
}
