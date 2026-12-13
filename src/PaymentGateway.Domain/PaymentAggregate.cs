namespace PaymentGateway.Domain;

public record PaymentAggregate : Payment
{
    public required string CardNumber { get; init; }
    public required string Cvv { get; init; }
    public Guid? AuthorizationCode { get; set; }
}