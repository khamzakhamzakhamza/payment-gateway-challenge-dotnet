using PaymentGateway.Core.Models;

namespace PaymentGateway.Api.Models.Responses;

internal static class PostPaymentResponseExtension
{
    internal static PostPaymentResponse ToPostPaymentResponse(this Payment payment) =>  new()
    {
        Id = payment.Id,
        Status = payment.Status,
        CardNumberLastFour = payment.CardNumberLastFour,
        ExpiryMonth = payment.ExpiryMonth,
        ExpiryYear = payment.ExpiryYear,
        Currency = payment.Currency,
        Amount = payment.Amount
    };
}