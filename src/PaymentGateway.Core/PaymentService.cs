using PaymentGateway.Domain;

namespace PaymentGateway.Core;

internal sealed class PaymentService(IBankService bankService, IDatabaseService databaseServices) : IPaymentService
{
    public async Task CreatePayment(PaymentAggregate payment, CancellationToken cancellationToken)
    {
        await bankService.MakePayment(payment, cancellationToken);

        // Always attempt to record the payment outcome after the bank call has completed
        await databaseServices.PersistPayment(payment, CancellationToken.None);
    }

    public Task<Payment?> GetPayment(Guid paymentId, CancellationToken cancellationToken)
    {
        return databaseServices.RetrievePayment(paymentId, cancellationToken);
    }
}