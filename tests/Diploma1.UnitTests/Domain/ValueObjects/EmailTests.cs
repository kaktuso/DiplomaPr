using Diploma1.Domain.ValueObjects;

namespace Diploma1.UnitTests.Domain.ValueObjects;

/// <summary>
/// Тесты для Value Object Email.
/// </summary>
public class EmailTests
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user@domain.org")]
    [InlineData("a@b.c")]
    public void Create_ValidEmail_ShouldReturnEmail(string input)
    {
        var email = Email.Create(input);

        Assert.Equal(input, email.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid")]
    [InlineData("no-at-sign")]
    public void Create_InvalidEmail_ShouldThrow(string? input)
    {
        Assert.Throws<ArgumentException>(() => Email.Create(input!));
    }

    [Fact]
    public void Equality_SameValue_ShouldBeEqual()
    {
        var email1 = Email.Create("test@example.com");
        var email2 = Email.Create("test@example.com");

        Assert.Equal(email1, email2);
    }

    [Fact]
    public void Equality_DifferentValue_ShouldNotBeEqual()
    {
        var email1 = Email.Create("test@example.com");
        var email2 = Email.Create("other@example.com");

        Assert.NotEqual(email1, email2);
    }
}
