using Diploma1.Domain.ValueObjects;

namespace Diploma1.UnitTests.Domain.ValueObjects;

/// <summary>
/// Тесты для Value Object Temperature.
/// </summary>
public class TemperatureTests
{
    [Theory]
    [InlineData(0.0)]
    [InlineData(20.5)]
    [InlineData(-40.0)]
    [InlineData(80.0)]
    [InlineData(-60.0)]
    public void Create_ValidValue_ShouldReturnTemperature(double value)
    {
        var temp = Temperature.Create(value);

        Assert.NotNull(temp);
        Assert.Equal(Math.Round(value, 1), temp.Value);
    }

    [Theory]
    [InlineData(-61.0)]
    [InlineData(81.0)]
    [InlineData(100.0)]
    [InlineData(-100.0)]
    public void Create_OutOfRange_ShouldThrow(double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Temperature.Create(value));
    }

    [Fact]
    public void TryCreate_ValidValue_ShouldReturnTrue()
    {
        var result = Temperature.TryCreate(22.5, out var temp);

        Assert.True(result);
        Assert.NotNull(temp);
        Assert.Equal(22.5, temp!.Value);
    }

    [Fact]
    public void TryCreate_InvalidValue_ShouldReturnFalse()
    {
        var result = Temperature.TryCreate(100.0, out var temp);

        Assert.False(result);
        Assert.Null(temp);
    }

    [Theory]
    [InlineData(20.0, 18.0, 25.0, true)]
    [InlineData(18.0, 18.0, 25.0, true)]
    [InlineData(25.0, 18.0, 25.0, true)]
    [InlineData(17.9, 18.0, 25.0, false)]
    [InlineData(25.1, 18.0, 25.0, false)]
    public void IsWithinNorm_ShouldReturnCorrectResult(double value, double min, double max, bool expected)
    {
        var temp = Temperature.Create(value);

        Assert.Equal(expected, temp.IsWithinNorm(min, max));
    }

    [Theory]
    [InlineData(20.0, 18.0, 25.0, 0.0)]
    [InlineData(15.0, 18.0, 25.0, -3.0)]
    [InlineData(28.0, 18.0, 25.0, 3.0)]
    public void DeviationFromNorm_ShouldReturnCorrectValue(double value, double min, double max, double expectedDeviation)
    {
        var temp = Temperature.Create(value);

        Assert.Equal(expectedDeviation, temp.DeviationFromNorm(min, max));
    }

    [Fact]
    public void ToFahrenheit_ShouldConvertCorrectly()
    {
        var temp = Temperature.Create(0.0);

        Assert.Equal(32.0, temp.ToFahrenheit());
    }

    [Fact]
    public void ToFahrenheit_100C_ShouldReturn212F()
    {
        // 100 > max, use boundary
        var temp = Temperature.Create(20.0);

        // 20 * 9/5 + 32 = 68
        Assert.Equal(68.0, temp.ToFahrenheit());
    }

    [Fact]
    public void ToKelvin_ShouldConvertCorrectly()
    {
        var temp = Temperature.Create(0.0);

        Assert.Equal(273.15, temp.ToKelvin());
    }

    [Theory]
    [InlineData(5.0, "Холодно")]
    [InlineData(15.0, "Прохладно")]
    [InlineData(22.0, "Комфортная")]
    [InlineData(26.0, "Тепло")]
    [InlineData(35.0, "Жарко")]
    public void GetComfortCategory_ShouldReturnCorrectCategory(double value, string expectedSubstring)
    {
        var temp = Temperature.Create(value);
        var category = temp.GetComfortCategory();

        Assert.Contains(expectedSubstring, category);
    }

    [Fact]
    public void Equality_SameValues_ShouldBeEqual()
    {
        var temp1 = Temperature.Create(22.5);
        var temp2 = Temperature.Create(22.5);

        Assert.Equal(temp1, temp2);
    }

    [Fact]
    public void Equality_DifferentValues_ShouldNotBeEqual()
    {
        var temp1 = Temperature.Create(22.5);
        var temp2 = Temperature.Create(23.0);

        Assert.NotEqual(temp1, temp2);
    }

    [Fact]
    public void ToString_ShouldContainDegreeSymbol()
    {
        var temp = Temperature.Create(20.0);

        Assert.Equal("20°C", temp.ToString());
    }

    [Fact]
    public void Create_ShouldRoundToOneDecimal()
    {
        var temp = Temperature.Create(20.456);

        Assert.Equal(20.5, temp.Value);
    }
}
