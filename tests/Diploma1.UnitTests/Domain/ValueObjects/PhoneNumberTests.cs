using Diploma1.Domain.ValueObjects;

namespace Diploma1.UnitTests.Domain.ValueObjects;

/// <summary>
/// Тесты для Value Object PhoneNumber.
/// </summary>
public class PhoneNumberTests
{
    [Theory]
    [InlineData("+375291234567")]
    [InlineData("80291234567")]
    [InlineData("375291234567")]
    [InlineData("+7 (999) 123-45-67")]
    [InlineData("1234567")]
    public void Create_ValidInput_ShouldReturnPhoneNumber(string input)
    {
        var phone = PhoneNumber.Create(input);

        Assert.NotNull(phone);
        Assert.False(string.IsNullOrWhiteSpace(phone.Value));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("123")]
    public void Create_InvalidInput_ShouldThrowArgumentException(string? input)
    {
        Assert.Throws<ArgumentException>(() => PhoneNumber.Create(input!));
    }

    [Fact]
    public void Create_ShouldNormalizePhoneNumber()
    {
        var phone = PhoneNumber.Create("+375 (29) 123-45-67");

        Assert.Equal("+375291234567", phone.Value);
    }

    [Fact]
    public void TryCreate_ValidInput_ShouldReturnTrue()
    {
        var success = PhoneNumber.TryCreate("+375291234567", out var result);

        Assert.True(success);
        Assert.NotNull(result);
    }

    [Fact]
    public void TryCreate_InvalidInput_ShouldReturnFalse()
    {
        var success = PhoneNumber.TryCreate("abc", out var result);

        Assert.False(success);
        Assert.Null(result);
    }

    [Fact]
    public void IsValid_ValidNumber_ShouldReturnTrue()
    {
        Assert.True(PhoneNumber.IsValid("+375291234567"));
    }

    [Fact]
    public void IsValid_InvalidNumber_ShouldReturnFalse()
    {
        Assert.False(PhoneNumber.IsValid("abc"));
        Assert.False(PhoneNumber.IsValid(""));
    }

    [Fact]
    public void ToFormattedString_12Digits_ShouldFormatCorrectly()
    {
        var phone = PhoneNumber.Create("+375291234567");
        var formatted = phone.ToFormattedString();

        Assert.Contains("375", formatted);
        Assert.Contains("29", formatted);
    }

    [Fact]
    public void ToFormattedString_11Digits_ShouldFormatCorrectly()
    {
        var phone = PhoneNumber.Create("+79991234567");
        var formatted = phone.ToFormattedString();

        Assert.Contains("999", formatted);
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var phone = PhoneNumber.Create("+375291234567");

        Assert.Equal("+375291234567", phone.ToString());
    }

    [Fact]
    public void Equality_SameNumbers_ShouldBeEqual()
    {
        var phone1 = PhoneNumber.Create("+375291234567");
        var phone2 = PhoneNumber.Create("+375 29 123 45 67");

        Assert.Equal(phone1, phone2);
    }

    [Fact]
    public void Equality_DifferentNumbers_ShouldNotBeEqual()
    {
        var phone1 = PhoneNumber.Create("+375291234567");
        var phone2 = PhoneNumber.Create("+375331234567");

        Assert.NotEqual(phone1, phone2);
    }
}
