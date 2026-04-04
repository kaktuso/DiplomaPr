using Diploma1.Domain.ValueObjects;

namespace Diploma1.UnitTests.Domain.ValueObjects;

/// <summary>
/// Тесты для Value Object WorkplaceConditions и WorkplaceNorms.
/// </summary>
public class WorkplaceConditionsTests
{
    [Fact]
    public void Create_ValidValues_ShouldSucceed()
    {
        var conditions = WorkplaceConditions.Create(22.0, 350.0, 50.0, 45.0);

        Assert.Equal(22.0, conditions.Temperature);
        Assert.Equal(350.0, conditions.Illumination);
        Assert.Equal(50.0, conditions.Noise);
        Assert.Equal(45.0, conditions.Humidity);
    }

    [Fact]
    public void Create_NegativeIllumination_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => WorkplaceConditions.Create(22.0, -1.0, 50.0, 45.0));
    }

    [Fact]
    public void Create_NegativeNoise_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => WorkplaceConditions.Create(22.0, 350.0, -1.0, 45.0));
    }

    [Fact]
    public void Create_HumidityOutOfRange_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => WorkplaceConditions.Create(22.0, 350.0, 50.0, -1.0));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => WorkplaceConditions.Create(22.0, 350.0, 50.0, 101.0));
    }

    [Fact]
    public void CheckViolations_NoViolations_ShouldReturnEmpty()
    {
        var conditions = WorkplaceConditions.Create(22.0, 350.0, 50.0, 45.0);
        var norms = WorkplaceNorms.OfficeDefaults();

        var violations = conditions.CheckViolations(norms);

        Assert.Empty(violations);
    }

    [Fact]
    public void CheckViolations_TemperatureViolation_ShouldDetect()
    {
        var conditions = WorkplaceConditions.Create(30.0, 350.0, 50.0, 45.0);
        var norms = WorkplaceNorms.OfficeDefaults(); // max temp 25

        var violations = conditions.CheckViolations(norms);

        Assert.Single(violations);
        Assert.Contains("Температура", violations[0]);
    }

    [Fact]
    public void CheckViolations_MultipleViolations_ShouldDetectAll()
    {
        var conditions = WorkplaceConditions.Create(30.0, 50.0, 100.0, 10.0);
        var norms = WorkplaceNorms.OfficeDefaults();

        var violations = conditions.CheckViolations(norms);

        Assert.True(violations.Count >= 3);
    }

    [Fact]
    public void HasViolations_NoViolations_ShouldReturnFalse()
    {
        var conditions = WorkplaceConditions.Create(22.0, 350.0, 50.0, 45.0);
        var norms = WorkplaceNorms.OfficeDefaults();

        Assert.False(conditions.HasViolations(norms));
    }

    [Fact]
    public void HasViolations_WithViolations_ShouldReturnTrue()
    {
        var conditions = WorkplaceConditions.Create(30.0, 350.0, 50.0, 45.0);
        var norms = WorkplaceNorms.OfficeDefaults();

        Assert.True(conditions.HasViolations(norms));
    }

    [Fact]
    public void ToString_ShouldContainAllValues()
    {
        var conditions = WorkplaceConditions.Create(22.0, 350.0, 50.0, 45.0);
        var str = conditions.ToString();

        Assert.Contains("22", str);
        Assert.Contains("350", str);
        Assert.Contains("50", str);
        Assert.Contains("45", str);
    }
}

public class WorkplaceNormsTests
{
    [Fact]
    public void Create_ValidNorms_ShouldSucceed()
    {
        var norms = WorkplaceNorms.Create(18.0, 25.0, 300.0, 65.0, 30.0, 60.0);

        Assert.Equal(18.0, norms.MinTemperature);
        Assert.Equal(25.0, norms.MaxTemperature);
        Assert.Equal(300.0, norms.MinIllumination);
        Assert.Equal(65.0, norms.MaxNoise);
        Assert.Equal(30.0, norms.MinHumidity);
        Assert.Equal(60.0, norms.MaxHumidity);
    }

    [Fact]
    public void Create_MinTempGreaterThanMax_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(
            () => WorkplaceNorms.Create(30.0, 18.0, 300.0, 65.0, 30.0, 60.0));
    }

    [Fact]
    public void Create_NegativeIllumination_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => WorkplaceNorms.Create(18.0, 25.0, -1.0, 65.0, 30.0, 60.0));
    }

    [Fact]
    public void OfficeDefaults_ShouldReturnValidNorms()
    {
        var norms = WorkplaceNorms.OfficeDefaults();

        Assert.Equal(18.0, norms.MinTemperature);
        Assert.Equal(25.0, norms.MaxTemperature);
        Assert.True(norms.MinIllumination > 0);
        Assert.True(norms.MaxNoise > 0);
    }

    [Fact]
    public void ProductionDefaults_ShouldReturnValidNorms()
    {
        var norms = WorkplaceNorms.ProductionDefaults();

        Assert.True(norms.MaxNoise > WorkplaceNorms.OfficeDefaults().MaxNoise);
    }

    [Fact]
    public void WarehouseDefaults_ShouldReturnValidNorms()
    {
        var norms = WorkplaceNorms.WarehouseDefaults();

        Assert.True(norms.MinTemperature <= 15.0);
    }

    [Fact]
    public void ToString_ShouldContainAllValues()
    {
        var norms = WorkplaceNorms.OfficeDefaults();
        var str = norms.ToString();

        Assert.Contains("Температура", str);
        Assert.Contains("Освещённость", str);
        Assert.Contains("Шум", str);
        Assert.Contains("Влажность", str);
    }
}
