namespace PaymentGateway.Core.Models;

public record PaymentAggregate : Payment
{
    public required Sensitive CardNumber { get; init; }
    public required Sensitive Cvv { get; init; }
}
