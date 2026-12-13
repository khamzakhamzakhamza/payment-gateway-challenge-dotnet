using PaymentGateway.Domain;

namespace PaymentGateway.Infrastructure.Database.Models;

internal static class AuditRecordExtensions
{
    public static AuditRecord ToAuditRecord(this PaymentAggregate payment) => new()
    {
        PaymentId = payment.Id,
        EventType = "PaymentProcessed",
        Status = payment.Status,
        CardNumberLastFour = payment.CardNumberLastFour,
        Currency = payment.Currency,
        Amount = payment.Amount,
        AuthorizationCode = payment.AuthorizationCode
    };
}