using EduLink.Domain.Common;
using EduLink.Domain.SharedKernel.ValueObjects;

namespace EduLink.UnitTest.Domain.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Constructor_StoresAmountAndNormalizesCurrencyToUpper()
    {
        var money = new Money(99.99m, "usd");

        Assert.Equal(99.99m, money.Amount);
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Constructor_NegativeAmount_ThrowsDomainException()
    {
        var ex = Assert.Throws<DomainException>(() => new Money(-1m, "USD"));

        Assert.Equal("Money amount cannot be negative.", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankCurrency_ThrowsDomainException(string? currency)
    {
        Assert.Throws<DomainException>(() => new Money(10m, currency!));
    }

    [Fact]
    public void Zero_ReturnsAmountZeroWithGivenCurrency()
    {
        var zero = Money.Zero("NPR");

        Assert.Equal(0m, zero.Amount);
        Assert.Equal("NPR", zero.Currency);
    }

    [Fact]
    public void Add_ReturnsSumWithSameCurrency()
    {
        var a = new Money(10m, "USD");
        var b = new Money(5.5m, "USD");

        var result = a.Add(b);

        Assert.Equal(15.5m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Add_DifferentCurrency_ThrowsDomainException()
    {
        var a = new Money(10m, "USD");
        var b = new Money(5m, "NPR");

        var ex = Assert.Throws<DomainException>(() => a.Add(b));

        Assert.Equal("Currency mismatch.", ex.Message);
    }

    [Fact]
    public void Add_DoesNotMutateOriginalInstances()
    {
        var a = new Money(10m, "USD");
        var b = new Money(5m, "USD");

        a.Add(b);

        Assert.Equal(10m, a.Amount);
        Assert.Equal(5m, b.Amount);
    }

    [Fact]
    public void Subtract_ReturnsDifference()
    {
        var a = new Money(10m, "USD");
        var b = new Money(3m, "USD");

        var result = a.Subtract(b);

        Assert.Equal(7m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Subtract_DifferentCurrency_ThrowsDomainException()
    {
        var a = new Money(10m, "USD");
        var b = new Money(3m, "NPR");

        Assert.Throws<DomainException>(() => a.Subtract(b));
    }

    [Fact]
    public void Subtract_ResultIsZero_IsAllowed()
    {
        var a = new Money(10m, "USD");
        var b = new Money(10m, "USD");

        var result = a.Subtract(b);

        Assert.Equal(0m, result.Amount);
    }

    [Fact]
    public void Subtract_LargerAmountThanOwned_ThrowsDomainException()
    {
        var a = new Money(3m, "USD");
        var b = new Money(10m, "USD");

        Assert.Throws<DomainException>(() => a.Subtract(b));
    }

    [Fact]
    public void Equality_IsValueBased()
    {
        var a = new Money(10m, "USD");
        var b = new Money(10m, "usd");
        var c = new Money(11m, "USD");

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }
}

public class AddressTests
{
    [Fact]
    public void Constructor_StoresAllComponents()
    {
        var address = new Address("Nepal", "Bagmati", "Kathmandu", "Thamel 1", "44600");

        Assert.Equal("Nepal", address.Country);
        Assert.Equal("Bagmati", address.State);
        Assert.Equal("Kathmandu", address.City);
        Assert.Equal("Thamel 1", address.Street);
        Assert.Equal("44600", address.PostalCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankCountry_ThrowsDomainException(string? country)
    {
        Assert.Throws<DomainException>(() =>
            new Address(country!, "State", "City", "Street", "Postal"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankCity_ThrowsDomainException(string? city)
    {
        Assert.Throws<DomainException>(() =>
            new Address("Country", "State", city!, "Street", "Postal"));
    }

    [Fact]
    public void Constructor_BlankStateStreetAndPostal_AreAllowed()
    {
        var address = new Address("Country", "", "City", "", "");

        Assert.Equal("Country", address.Country);
        Assert.Equal("City", address.City);
        Assert.Empty(address.State);
        Assert.Empty(address.Street);
        Assert.Empty(address.PostalCode);
    }

    [Fact]
    public void Equality_IsValueBased()
    {
        var a = new Address("Nepal", "Bagmati", "Kathmandu", "Thamel", "44600");
        var b = new Address("Nepal", "Bagmati", "Kathmandu", "Thamel", "44600");
        var c = new Address("Nepal", "Bagmati", "Kathmandu", "Thamel", "44601");

        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }
}

public class FileMetadataTests
{
    [Fact]
    public void Constructor_StoresAllComponents()
    {
        var metadata = new FileMetadata("resume.pdf", "application/pdf", 1024);

        Assert.Equal("resume.pdf", metadata.FileName);
        Assert.Equal("application/pdf", metadata.ContentType);
        Assert.Equal(1024, metadata.FileSize);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankFileName_ThrowsDomainException(string? fileName)
    {
        Assert.Throws<DomainException>(() =>
            new FileMetadata(fileName!, "application/pdf", 100));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_NonPositiveFileSize_ThrowsDomainException(long fileSize)
    {
        Assert.Throws<DomainException>(() =>
            new FileMetadata("file.txt", "text/plain", fileSize));
    }

    [Fact]
    public void Constructor_BlankContentType_IsAllowed()
    {
        var metadata = new FileMetadata("file.bin", "", 100);

        Assert.Empty(metadata.ContentType);
    }
}
