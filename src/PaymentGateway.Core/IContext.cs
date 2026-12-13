namespace PaymentGateway.Core;

public interface IContext
{
    Guid CorrelationId { get; }
}