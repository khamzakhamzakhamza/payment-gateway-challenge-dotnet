using PaymentGateway.Domain;
using PaymentGateway.Infrastructure.Database.Models;

namespace PaymentGateway.Infrastructure.Database;

internal interface IPaymentRepository
{
    void AddAndAudit(Payment payment, AuditRecord auditRecord);

    Payment? Get(Guid paymentId);
}