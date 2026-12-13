namespace PaymentGateway.Api.UnitTests.Mocks;

public sealed class TimeProviderMock(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}