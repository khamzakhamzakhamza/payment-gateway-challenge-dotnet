using Microsoft.Extensions.Logging;

using NSubstitute;

using PaymentGateway.Domain;
using PaymentGateway.Shared;

using Xunit;

namespace PaymentGateway.Core.UnitTests;

public class PaymentServiceTests
{
    private readonly IBankService _bankService;
    private readonly IDatabaseService _databaseService;
    private readonly ILogger<PaymentService> _logger;
    private readonly IContext _context;
    private readonly PaymentService _paymentService;

    public PaymentServiceTests()
    {
        _bankService = Substitute.For<IBankService>();
        _databaseService = Substitute.For<IDatabaseService>();
        _logger = Substitute.For<ILogger<PaymentService>>();
        _context = Substitute.For<IContext>();
        _paymentService = new PaymentService(_bankService, _databaseService, _logger, _context);
    }

    [Fact]
    public async Task CreatePayment_WhenCalled_CallsBankService()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder().Build();
        var cancellationToken = CancellationToken.None;

        // Act
        await _paymentService.CreatePayment(payment, cancellationToken);

        // Assert
        await _bankService.Received(1).MakePayment(payment, cancellationToken);
    }

    [Fact]
    public async Task CreatePayment_WhenCalled_PersistsPaymentAfterBankCall()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder().Build();
        var cancellationToken = CancellationToken.None;

        // Act
        await _paymentService.CreatePayment(payment, cancellationToken);

        // Assert
        Received.InOrder(async () =>
        {
            await _bankService.MakePayment(payment, cancellationToken);
            await _databaseService.PersistPayment(payment, CancellationToken.None);
        });
    }

    [Fact]
    public async Task CreatePayment_WhenCalled_PassesSamePaymentInstanceToPersistence()
    {
        // Arrange
        var payment = new PaymentAggregateBuilder().Build();

        // Act
        await _paymentService.CreatePayment(payment, CancellationToken.None);

        // Assert
        await _databaseService.Received(1).PersistPayment(
            Arg.Is<PaymentAggregate>(persistedPayment => ReferenceEquals(persistedPayment, payment)),
            CancellationToken.None);
    }
}