using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Domain.Enums;
using PaymentGateway.Shared;

using Xunit;

namespace PaymentGateway.Api.UnitTests;

public class PostPaymentResponseExtensionTests
{
    [Fact]
    public void ToResponse_WhenCalled_MapsPaymentToPostPaymentResponse()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder()
            .SetId(Guid.NewGuid())
            .SetStatus(PaymentStatus.Authorized)
            .SetCardNumber("1234567890123456")
            .SetExpiryMonth(12)
            .SetExpiryYear(2026)
            .SetCurrency("GBP")
            .SetAmount(100)
            .SetCvv("123")
            .Build();

        // Act
        var result = payment.ToPostPaymentResponse();

        // Assert
        Assert.Equal(payment.Id, result.Id);
        Assert.Equal(payment.Status, result.Status);
        Assert.Equal(payment.CardNumberLastFour, result.CardNumberLastFour);
        Assert.Equal(payment.ExpiryMonth, result.ExpiryMonth);
        Assert.Equal(payment.ExpiryYear, result.ExpiryYear);
        Assert.Equal(payment.Currency, result.Currency);
        Assert.Equal(payment.Amount, result.Amount);
    }
}