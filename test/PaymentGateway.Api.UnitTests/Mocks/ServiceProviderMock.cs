namespace PaymentGateway.Api.UnitTests.Mocks;

public sealed class ServiceProviderMock(TimeProvider timeProvider) : IServiceProvider
{
    public object? GetService(Type serviceType)
    {
        return serviceType == typeof(TimeProvider) ? timeProvider : null;
    }
}