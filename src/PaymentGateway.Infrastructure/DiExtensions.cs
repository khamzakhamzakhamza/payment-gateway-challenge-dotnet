using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http.Resilience;

using PaymentGateway.Core;
using PaymentGateway.Infrastructure.Bank;
using PaymentGateway.Infrastructure.Database;

using Polly;

namespace PaymentGateway.Infrastructure;

public static class DiExtensions
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        var bankUrl = builder.Configuration.GetValue<string>("Services:bank")
            ?? throw new ApplicationException("Bank service URL is not provided");
    
        builder.Services.AddHttpClient<IBankClient, BankClient>(client 
            => client.BaseAddress = new Uri(bankUrl))
                .AddResilienceHandler("bank-pipeline", pipeline =>
                {
                    pipeline.AddTimeout(TimeSpan.FromSeconds(10));
                    pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                    {
                        FailureRatio = 0.1,
                        MinimumThroughput = 10,
                        SamplingDuration = TimeSpan.FromSeconds(30),
                        BreakDuration = TimeSpan.FromSeconds(5)
                    });
                });

        builder.Services.AddScoped<IBankService, BankService>();

        builder.Services.AddSingleton<IPaymentRepository, PaymentRepository>();
        builder.Services.AddScoped<IDatabaseService, DatabaseService>();

        return builder;
    } 
}