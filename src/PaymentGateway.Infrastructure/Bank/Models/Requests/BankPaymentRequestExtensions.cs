using PaymentGateway.Core.Models;

namespace PaymentGateway.Infrastructure.Bank.Models.Requests;

internal static class BankPaymentExtensions
{
    internal static BankPaymentRequest ToBankRequest(this PaymentAggregate payment) => new()
    {
        CardNumber = payment.CardNumber.Value,
        ExpiryDate = $"{payment.ExpiryMonth:D2}/{payment.ExpiryYear}",
        Currency = payment.Currency,
        Amount = payment.Amount,
        Cvv = payment.Cvv.Value
    };
}