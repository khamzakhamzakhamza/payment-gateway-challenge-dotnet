using Microsoft.Extensions.Logging;

using PaymentGateway.Core.Models;

namespace PaymentGateway.Core;

internal sealed class PaymentService(
    IBankService bankService, 
    IDatabaseService databaseServices, 
    ILogger<PaymentService> logger) : IPaymentService
{
    public async Task CreatePayment(PaymentAggregate payment, CancellationToken cancellationToken)
    {
        var correlationId = Guid.NewGuid();

        try 
        {
            logger.LogInformation(
                "{CorrelationId} - Creating payment {Payment}",
                correlationId,
                payment);

            await bankService.MakePayment(payment, cancellationToken);

            logger.LogInformation(
                "{CorrelationId} - Bank call completed for payment {Payment}",
                correlationId,
                payment);

            await databaseServices.PersistPayment(payment, CancellationToken.None);

            logger.LogInformation(
                "{CorrelationId} - Payment persisted successfully {Payment}",
                correlationId,
                payment);
        } 
        catch(Exception ex)
        {
            logger.LogError(
                "{CorrelationId} - Payment faild {Payment}, {ErrorMessage}",
                correlationId,
                payment,
                ex.Message);

            throw;
        }
    }

    public async Task<Payment?> GetPayment(Guid paymentId, CancellationToken cancellationToken)
    {
        var correlationId = Guid.NewGuid();

        try {
            logger.LogInformation(
                "{CorrelationId} - Retrieving payment {PaymentId}",
                correlationId,
                paymentId);

            var payment = await databaseServices.RetrievePayment(paymentId, cancellationToken);

            logger.LogInformation(
                "{CorrelationId} - Retrieved payment {Payment}",
                correlationId,
                payment);

            return payment;
        }
        catch(Exception ex)
        {
            logger.LogError(
                "{CorrelationId} - Payment retrieval faild {PaymentId}, {ErrorMessage}",
                correlationId,
                paymentId,
                ex.Message);

            throw;
        }
    }
}