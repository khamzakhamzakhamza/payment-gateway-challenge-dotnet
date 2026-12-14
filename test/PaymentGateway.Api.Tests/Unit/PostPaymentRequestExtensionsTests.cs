using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Tests.Shared;

using Xunit;

namespace PaymentGateway.Api.Tests.Unit;

public class PostPaymentRequestExtensionsTests
{
    [Fact]
    public void ToPayment_WhenCalled_MapsRequestToPayment()
    {
        // Arrange
        var request = new PostPaymentRequestBuilder()
            .SetCardNumber("1234567890123456")
            .SetExpiryMonth(12)
            .SetExpiryYear(2026)
            .SetCurrency("GBP")
            .SetAmount(100)
            .SetCvv("123")
            .Build();

        // Act
        var result = request.ToPayment();
        
        // Assert
        Assert.Equal(request.CardNumber, result.CardNumber.Value);
        Assert.Equal("3456", result.CardNumberLastFour);
        Assert.Equal(request.ExpiryMonth, result.ExpiryMonth);
        Assert.Equal(request.ExpiryYear, result.ExpiryYear);
        Assert.Equal(request.Currency, result.Currency);
        Assert.Equal(request.Amount, result.Amount);
        Assert.Equal(request.Cvv, result.Cvv.Value);
    }
}