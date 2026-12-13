using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using PaymentGateway.Core;
using PaymentGateway.Infrastructure.Bank;
using PaymentGateway.Infrastructure.Database;

namespace PaymentGateway.Infrastructure;

public static class DiExtensions
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        var bankUrl = builder.Configuration.GetValue<string>("Services:bank")
            ?? throw new ApplicationException("Bank service URL is not provided");
    
        builder.Services.AddHttpClient<IBankClient, BankClient>(client 
            => client.BaseAddress = new Uri(bankUrl))
            .AddStandardResilienceHandler();

        builder.Services.AddScoped<IBankService, BankService>();

        builder.Services.AddSingleton<IPaymentRepository, PaymentRepository>();
        builder.Services.AddScoped<IDatabaseService, DatabaseService>();

        return builder;
    } 
}