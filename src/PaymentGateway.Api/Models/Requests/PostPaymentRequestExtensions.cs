using PaymentGateway.Core.Models;
using PaymentGateway.Core.Models.Enums;

namespace PaymentGateway.Api.Models.Requests;

internal static class PostPaymentRequestExtensions
{
    internal static PaymentAggregate ToPayment(this PostPaymentRequest request) => new()
    {
        Id = Guid.NewGuid(),
        Status = PaymentStatus.Pending,
        CardNumber = request.CardNumber,
        ExpiryMonth = request.ExpiryMonth,
        CardNumberLastFour = request.CardNumber[^4..],
        ExpiryYear = request.ExpiryYear,
        Currency = request.Currency,
        Amount = request.Amount,
        Cvv = request.Cvv
    };
}