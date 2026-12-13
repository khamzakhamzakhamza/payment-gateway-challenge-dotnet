using PaymentGateway.Domain;

namespace PaymentGateway.Infrastructure.Database;

internal interface IPaymentRepository
{
    void AddAndAudit(PaymentAggregate payment);

    Payment? Get(Guid paymentId);
}