namespace PaymentGateway.Api.Tests.Unit.Mocks;

public sealed class TimeProviderMock(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}