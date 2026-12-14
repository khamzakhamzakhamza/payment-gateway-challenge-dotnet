using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NSubstitute;
using NSubstitute.ClearExtensions;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Infrastructure.Bank;

namespace PaymentGateway.Api.Tests.Integration;

public sealed class PaymentsControllerFixture : IDisposable
{
    private readonly WebApplicationFactory<PaymentsController> _factory;

    internal IBankClient BankClient { get; }
    public HttpClient Client { get; }

    public PaymentsControllerFixture()
    {
        BankClient = Substitute.For<IBankClient>();

        _factory = new WebApplicationFactory<PaymentsController>()
            .WithWebHostBuilder(builder =>
                builder.ConfigureServices(services 
                    => ((ServiceCollection)services)
                            .RemoveAll<IBankClient>()
                            .AddSingleton(BankClient)
            ));

        Client = _factory.CreateClient();
    }

    public void ResetMocks() => BankClient.ClearSubstitute(ClearOptions.All);

    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
    }
}
