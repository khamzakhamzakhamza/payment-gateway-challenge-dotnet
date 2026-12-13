namespace PaymentGateway.Core;

internal sealed class Context : IContext
{
    public Guid CorrelationId { get; } = Guid.NewGuid();
}