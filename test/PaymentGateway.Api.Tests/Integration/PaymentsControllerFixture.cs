using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NSubstitute;
using NSubstitute.ClearExtensions;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Core;

namespace PaymentGateway.Api.Tests.Integration;

public sealed class PaymentsControllerFixture : IDisposable
{
    private readonly WebApplicationFactory<PaymentsController> _factory;

    public IBankService BankService { get; }
    public IDatabaseService DatabaseService { get; }
    public HttpClient Client { get; }

    public PaymentsControllerFixture()
    {
        BankService = Substitute.For<IBankService>();
        DatabaseService = Substitute.For<IDatabaseService>();

        _factory = new WebApplicationFactory<PaymentsController>()
            .WithWebHostBuilder(builder =>
                builder.ConfigureServices(services 
                    => ((ServiceCollection)services)
                            .RemoveAll<IBankService>()
                            .RemoveAll<IDatabaseService>()
                            .AddSingleton(BankService)
                            .AddSingleton(DatabaseService)
            ));

        Client = _factory.CreateClient();
    }

    public void ResetMocks()
    {
        BankService.ClearSubstitute(ClearOptions.All);
        DatabaseService.ClearSubstitute(ClearOptions.All);
    }

    public void Dispose()
    {
        Client.Dispose();
        _factory.Dispose();
    }
}