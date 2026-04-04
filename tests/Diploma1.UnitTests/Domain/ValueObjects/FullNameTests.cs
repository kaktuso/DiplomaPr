using Diploma1.Domain.ValueObjects;

namespace Diploma1.UnitTests.Domain.ValueObjects;

/// <summary>
/// Тесты для Value Object FullName.
/// </summary>
public class FullNameTests
{
    [Fact]
    public void Create_WithMiddleName_ShouldStoreAllParts()
    {
        var name = new FullName("Иван", "Иванов", "Иванович");

        Assert.Equal("Иван", name.FirstName);
        Assert.Equal("Иванов", name.LastName);
        Assert.Equal("Иванович", name.MiddleName);
    }

    [Fact]
    public void Create_WithoutMiddleName_ShouldAllowNull()
    {
        var name = new FullName("Иван", "Иванов");

        Assert.Equal("Иван", name.FirstName);
        Assert.Equal("Иванов", name.LastName);
        Assert.Null(name.MiddleName);
    }

    [Fact]
    public void ToString_WithMiddleName_ShouldIncludeAll()
    {
        var name = new FullName("Иван", "Иванов", "Иванович");
        var str = name.ToString();

        Assert.Equal("Иванов Иван Иванович", str);
    }

    [Fact]
    public void ToString_WithoutMiddleName_ShouldOmitMiddle()
    {
        var name = new FullName("Иван", "Иванов");
        var str = name.ToString();

        Assert.Equal("Иванов Иван", str);
    }

    [Fact]
    public void Equality_SameNames_ShouldBeEqual()
    {
        var name1 = new FullName("Иван", "Иванов", "Иванович");
        var name2 = new FullName("Иван", "Иванов", "Иванович");

        Assert.Equal(name1, name2);
    }

    [Fact]
    public void Equality_DifferentNames_ShouldNotBeEqual()
    {
        var name1 = new FullName("Иван", "Иванов");
        var name2 = new FullName("Пётр", "Петров");

        Assert.NotEqual(name1, name2);
    }
}
