using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Validation;

using Xunit;

namespace PaymentGateway.Api.Tests.Unit;

public class SupportedCurrencyAttributeTests
{
    private readonly SupportedCurrencyAttribute _attribute = new();

    [Theory]
    [InlineData("GBP")]
    [InlineData("USD")]
    [InlineData("EUR")]
    public void GetValidationResult_WhenCurrencyIsSupported_ReturnsSuccess(string currency)
    {
        // Act
        var result = Validate(currency);

        // Assert
        Assert.Equal(ValidationResult.Success, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void GetValidationResult_WhenCurrencyIsMissing_ReturnsRequiredError(string? currency)
    {
        // Act
        var result = Validate(currency);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Currency is required.", result!.ErrorMessage);
        Assert.Contains("Currency", result.MemberNames);
    }

    [Theory]
    [InlineData("UAH")]
    [InlineData("gbp")]
    public void GetValidationResult_WhenCurrencyIsNotSupported_ReturnsValidationError(string currency)
    {
        // Act
        var result = Validate(currency);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Currency must be one of: GBP, USD, EUR.", result!.ErrorMessage);
        Assert.Contains("Currency", result.MemberNames);
    }

    private ValidationResult? Validate(string? currency)
    {
        var context = new ValidationContext(new object())
        {
            MemberName = "Currency"
        };

        return _attribute.GetValidationResult(currency, context);
    }
}