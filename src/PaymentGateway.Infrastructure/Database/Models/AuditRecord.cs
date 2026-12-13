using PaymentGateway.Domain.Enums;

namespace PaymentGateway.Infrastructure.Database.Models;

internal record AuditRecord
{
    public required Guid CorrelationId { get; init; }
    public required Guid PaymentId { get; init; } 
    public required string EventType { get; init; }
    public required PaymentStatus Status { get; init; }
    public required string CardNumberLastFour { get; init; }
    public required string Currency { get; init; }
    public required int Amount { get; init; }
    public required Guid? AuthorizationCode { get; init; }
    public DateTime TimestampUtc { get; } = DateTime.UtcNow;
}