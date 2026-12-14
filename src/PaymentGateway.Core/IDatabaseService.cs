using PaymentGateway.Core.Models;

namespace PaymentGateway.Core;

public interface IDatabaseService
{
    Task PersistPayment(PaymentAggregate payment, CancellationToken cancellationToken);

    Task<Payment?> RetrievePayment(Guid paymentId, CancellationToken cancellationToken);
}