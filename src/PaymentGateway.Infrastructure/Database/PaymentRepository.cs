using System.Collections.Concurrent;

using PaymentGateway.Domain;
using PaymentGateway.Infrastructure.Database.Models;

namespace PaymentGateway.Infrastructure.Database;

internal class PaymentRepository : IPaymentRepository
{
    private readonly ConcurrentDictionary<Guid, Payment> _paymentStorage = [];
    private readonly ConcurrentBag<AuditRecord> _auditStorage = [];

    public void AddAndAudit(Payment payment, AuditRecord auditRecord)
    {
        if (!_paymentStorage.TryAdd(payment.Id, payment))
        {
            throw new InvalidOperationException($"Payment with id '{payment.Id}' already exists.");
        }
        
        _auditStorage.Add(auditRecord);
    }

    public Payment? Get(Guid paymentId) => _paymentStorage.GetValueOrDefault(paymentId);
}