using NSubstitute;

using PaymentGateway.Core.Models.Enums;
using PaymentGateway.Infrastructure.Bank;
using PaymentGateway.Infrastructure.Bank.Models.Requests;
using PaymentGateway.Infrastructure.Bank.Models.Responses;
using PaymentGateway.Tests.Shared;

using Xunit;

namespace PaymentGateway.Infrastructure.Tests;

public class BankServiceTests
{
    private readonly IBankClient _bankClient;
    private readonly BankService _bankService;

    public BankServiceTests()
    {
        _bankClient = Substitute.For<IBankClient>();
        _bankService = new BankService(_bankClient);
    }

    [Fact]
    public async Task MakePayment_WhenBankAuthorizesPayment_SetsAuthorizedStatusAndAuthorizationCode()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder()
            .SetStatus(PaymentStatus.Pending)
            .Build();

        var expectedAuthorizationCode = Guid.NewGuid();

        _bankClient.PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BankPaymentResponse
            {
                Authorized = true,
                AuthorizationCode = expectedAuthorizationCode.ToString()
            });

        // Act
        await _bankService.MakePayment(payment, CancellationToken.None);

        // Assert
        Assert.Equal(PaymentStatus.Authorized, payment.Status);
        Assert.Equal(expectedAuthorizationCode, payment.AuthorizationCode);
    }

    [Fact]
    public async Task MakePayment_WhenBankDeclinesPayment_SetsDeclinedStatusAndNullAuthorizationCode()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder()
            .SetStatus(PaymentStatus.Pending)
            .Build();

        _bankClient.PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BankPaymentResponse
            {
                Authorized = false,
                AuthorizationCode = string.Empty
            });

        // Act
        await _bankService.MakePayment(payment, CancellationToken.None);

        // Assert
        Assert.Equal(PaymentStatus.Declined, payment.Status);
        Assert.Null(payment.AuthorizationCode);
    }

    [Fact]
    public async Task MakePayment_WhenCalled_PassesMappedRequestToBankClient()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder()
            .SetExpiryMonth(4)
            .SetExpiryYear(2027)
            .Build();

        _bankClient.PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BankPaymentResponse
            {
                Authorized = true,
                AuthorizationCode = Guid.NewGuid().ToString()
            });

        // Act
        await _bankService.MakePayment(payment, CancellationToken.None);

        // Assert
        await _bankClient.Received(1).PostPayment(
            Arg.Is<BankPaymentRequest>(request => request.ExpiryDate == "04/2027"),
            Arg.Any<CancellationToken>());
    }
}