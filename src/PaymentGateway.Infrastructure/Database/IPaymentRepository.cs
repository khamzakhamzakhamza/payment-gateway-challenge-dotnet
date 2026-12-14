using PaymentGateway.Core.Models;

namespace PaymentGateway.Infrastructure.Database;

internal interface IPaymentRepository
{
    void Add(Payment payment);

    Payment? Get(Guid paymentId);
}