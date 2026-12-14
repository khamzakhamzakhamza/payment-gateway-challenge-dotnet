using PaymentGateway.Core.Models;

namespace PaymentGateway.Api.Models.Responses;

internal static class GetPaymentResponseExtension
{
    internal static GetPaymentResponse ToGetPaymentResponse(this Payment payment) =>  new()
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