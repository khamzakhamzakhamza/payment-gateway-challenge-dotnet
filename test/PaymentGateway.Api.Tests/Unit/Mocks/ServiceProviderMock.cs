namespace PaymentGateway.Api.Tests.Unit.Mocks;

public sealed class ServiceProviderMock(TimeProvider timeProvider) : IServiceProvider
{
    public object? GetService(Type serviceType)
    {
        return serviceType == typeof(TimeProvider) ? timeProvider : null;
    }
}