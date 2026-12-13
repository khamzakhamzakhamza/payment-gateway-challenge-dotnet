using PaymentGateway.Core;
using PaymentGateway.Domain;

namespace PaymentGateway.Infrastructure.Database;

internal class DatabaseService(IPaymentRepository paymentRepository) : IDatabaseService
{
    public Task PersistPayment(PaymentAggregate payment, CancellationToken cancellationToken)
    {
        paymentRepository.AddAndAudit(payment);
        return Task.CompletedTask;
    }

    public Task<Payment?> RetrievePayment(Guid paymentId, CancellationToken cancellationToken)
        => Task.FromResult(paymentRepository.Get(paymentId));
}