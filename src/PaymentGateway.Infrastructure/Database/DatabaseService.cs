using PaymentGateway.Core;
using PaymentGateway.Domain;
using PaymentGateway.Infrastructure.Database.Models;

namespace PaymentGateway.Infrastructure.Database;

internal class DatabaseService(IPaymentRepository paymentRepository, IContext context) : IDatabaseService
{
    public Task PersistPayment(PaymentAggregate payment, CancellationToken cancellationToken)
    {
        paymentRepository.AddAndAudit(payment, payment.ToAuditRecord(context.CorrelationId));
        return Task.CompletedTask;
    }

    public Task<Payment?> RetrievePayment(Guid paymentId, CancellationToken cancellationToken)
        => Task.FromResult(paymentRepository.Get(paymentId));
}