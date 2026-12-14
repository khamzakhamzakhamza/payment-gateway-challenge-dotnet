using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Tests.Shared;
using PaymentGateway.Api.Tests.Unit.Mocks;

using Xunit;

namespace PaymentGateway.Api.Tests.Unit;

public class PostPaymentRequestTests
{
    private readonly DateTime _utcNow = new(2026, 12, 1);

    [Fact]
    public void Validate_WhenRequestIsValid_ReturnsNoValidationErrors()
    {
        // Arrange
        var request = new PostPaymentRequestBuilder().Build();

        // Act
        var results = Validate(request);

        // Assert
        Assert.Empty(results);
    }

    [Theory]
    [InlineData("1234567890123")]          // 13 chars
    [InlineData("12345678901234567890")]   // 20 chars
    [InlineData("1234abcd567890")]
    [InlineData("1234-5678-9012-34")]
    [InlineData("cardnumber12345")]
    [InlineData("2222405343248877\n")]
    [InlineData("\u0662\u0662\u0662\u0662\u0664\u0660\u0665\u0663\u0664\u0663\u0662\u0664\u0668\u0668\u0667\u0667")] // Arabic-Indic digits
    public void Validate_WhenCardNumberIsInvalid_ReturnsValidationError(string cardNumber)
    {
        // Arrange
        var request = new PostPaymentRequestBuilder()
            .SetCardNumber(cardNumber)
            .Build();

        // Act
        var results = Validate(request);

        // Assert
        Assert.Single(results);
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(PostPaymentRequest.CardNumber)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Validate_WhenExpiryMonthIsOutsideAllowedRange_ReturnsValidationError(int expiryMonth)
    {
        // Arrange
        var request = new PostPaymentRequestBuilder()
            .SetExpiryMonth(expiryMonth)
            .Build();

        // Act
        var results = Validate(request);

        // Assert
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(PostPaymentRequest.ExpiryMonth)));
    }

    [Theory]
    [InlineData(01, 2027, true)]
    [InlineData(12, 2026, true)]
    [InlineData(11, 2026, false)]
    public void Validate_WhenExpiryDateIsComparedToCurrentDate_ReturnsExpectedValidationResult(int month, int year, bool validationSuccess)
    {
        // Arrange
        var request = new PostPaymentRequestBuilder()
            .SetExpiryMonth(month)
            .SetExpiryYear(year)    
            .Build();

        // Act
        var results = Validate(request);

        // Assert
        if (validationSuccess)
        {
            Assert.Empty(results);   
            return;     
        }
        
        Assert.Single(results);
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(PostPaymentRequest.ExpiryMonth)));
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(PostPaymentRequest.ExpiryYear)));
    }

    [Theory]
    [InlineData("GB")]
    [InlineData("USDD")]
    public void Validate_WhenCurrencyIsNotExactlyThreeCharactersLong_ReturnsValidationError(string currency)
    {
        var request = new PostPaymentRequestBuilder()
            .SetCurrency(currency)
            .Build();
        
        // Act
        var results = Validate(request);
        
        // Assert
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(PostPaymentRequest.Currency)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_WhenAmountIsZeroOrNegative_ReturnsValidationError(int amount)
    {
        var request = new PostPaymentRequestBuilder()
            .SetAmount(amount)
            .Build();

        // Act
        var results = Validate(request);

        // Assert
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(PostPaymentRequest.Amount)));
    }

    [Theory]
    [InlineData("12")]
    [InlineData("12345")]
    [InlineData("12a")]
    [InlineData("abcd")]
    [InlineData("123\n")]
    [InlineData("\u0661\u0662\u0663")] // Arabic-Indic digits
    public void Validate_WhenCvvIsInvalid_ReturnsValidationError(string cvv)
    {
        var request = new PostPaymentRequestBuilder()
            .SetCvv(cvv)
            .Build();

        // Act
        var results = Validate(request);

        // Assert
        Assert.Contains(results, x => x.MemberNames.Contains(nameof(PostPaymentRequest.Cvv)));
    }

    private List<ValidationResult> Validate(PostPaymentRequest request)
    {
        var timeProvider = new TimeProviderMock(_utcNow);
        var serviceProvider = new ServiceProviderMock(timeProvider);
        var context = new ValidationContext(request, serviceProvider, null);

        List<ValidationResult> results = [];
        Validator.TryValidateObject(request, context, results, validateAllProperties: true);
        return results;
    }
}