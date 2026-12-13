using Microsoft.Extensions.Logging;

using PaymentGateway.Domain;

namespace PaymentGateway.Core;

internal sealed class PaymentService(
    IBankService bankService, 
    IDatabaseService databaseServices, 
    ILogger<PaymentService> logger,
    IContext context) : IPaymentService
{
    public async Task CreatePayment(PaymentAggregate payment, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "{CorrelationId} - Creating payment {Payment}",
            context.CorrelationId,
            payment);

        await bankService.MakePayment(payment, cancellationToken);

        logger.LogInformation(
            "{CorrelationId} - Bank call completed for payment {Payment}",
            context.CorrelationId,
            payment);

        await databaseServices.PersistPayment(payment, CancellationToken.None);

        logger.LogInformation(
            "{CorrelationId} - Payment persisted successfully {Payment}",
            context.CorrelationId,
            payment);
    }

    public async Task<Payment?> GetPayment(Guid paymentId, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "{CorrelationId} - Retrieving payment {PaymentId}",
            context.CorrelationId,
            paymentId);

        var payment = await databaseServices.RetrievePayment(paymentId, cancellationToken);

        logger.LogInformation(
            "{CorrelationId} - Retrieved payment {Payment}",
            context.CorrelationId,
            payment);

        return payment;
    }
}