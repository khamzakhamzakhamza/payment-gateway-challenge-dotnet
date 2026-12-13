using PaymentGateway.Domain;

namespace PaymentGateway.Core;

public interface IBankService
{
    Task MakePayment(PaymentAggregate payment, CancellationToken cancellationToken);
}