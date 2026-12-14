using System.Collections.Concurrent;

using PaymentGateway.Core.Models;

namespace PaymentGateway.Infrastructure.Database;

internal class PaymentRepository : IPaymentRepository
{
    private readonly ConcurrentDictionary<Guid, Payment> _paymentStorage = [];

    public void Add(Payment payment)
    {
        if (!_paymentStorage.TryAdd(payment.Id, payment))
        {
            throw new InvalidOperationException($"Payment with id '{payment.Id}' already exists.");
        }
    }

    public Payment? Get(Guid paymentId) => _paymentStorage.GetValueOrDefault(paymentId);
}