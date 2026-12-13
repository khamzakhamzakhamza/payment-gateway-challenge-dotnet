using PaymentGateway.Domain;

namespace PaymentGateway.Infrastructure.Database.Models;

internal static class AuditRecordExtensions
{
    public static AuditRecord ToAuditRecord(this PaymentAggregate payment, Guid correlationId) => new()
    {
        CorrelationId = correlationId,
        PaymentId = payment.Id,
        EventType = "PaymentProcessed",
        Status = payment.Status,
        CardNumberLastFour = payment.CardNumberLastFour,
        Currency = payment.Currency,
        Amount = payment.Amount,
        AuthorizationCode = payment.AuthorizationCode
    };
}