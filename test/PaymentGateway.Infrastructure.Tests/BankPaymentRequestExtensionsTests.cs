using PaymentGateway.Infrastructure.Bank.Models.Requests;
using PaymentGateway.Tests.Shared;

using Xunit;

namespace PaymentGateway.Infrastructure.UnitTests;

public class BankPaymentRequestExtensionsTests
{
    [Fact]
    public void ToBankRequest_WhenCalled_MapsPaymentToBankPaymentRequest()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder()
            .SetCardNumber("1234567890123456")
            .SetExpiryMonth(4)
            .SetExpiryYear(2027)
            .SetCurrency("GBP")
            .SetAmount(100)
            .SetCvv("123")
            .Build();

        // Act
        var result = payment.ToBankRequest();

        // Assert
        Assert.Equal(payment.CardNumber.Value, result.CardNumber);
        Assert.Equal("04/2027", result.ExpiryDate);
        Assert.Equal(payment.Currency, result.Currency);
        Assert.Equal(payment.Amount, result.Amount);
        Assert.Equal(payment.Cvv.Value, result.Cvv);
    }
}