using PaymentGateway.Domain;

namespace PaymentGateway.Core;

public interface IPaymentService
{
    Task CreatePayment(PaymentAggregate payment, CancellationToken cancellationToken);

    Task<Payment?> GetPayment(Guid paymentId, CancellationToken cancellationToken);
}