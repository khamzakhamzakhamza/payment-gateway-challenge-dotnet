using PaymentGateway.Core.Models.Enums;

namespace PaymentGateway.Core.Models;

public record Payment
{
    public required Guid Id { get; init; } 
    public required PaymentStatus Status { get; set; }
    public required string CardNumberLastFour { get; init; }
    public required int ExpiryMonth { get; init; }
    public required int ExpiryYear { get; init; }
    public required string Currency { get; init; }
    public required int Amount { get; init; }

    public Payment ToPayment() => new Payment(this);
}