using Microsoft.Extensions.DependencyInjection;

namespace PaymentGateway.Core;

public static class DiExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IContext, Context>();
        return services;
    } 
}