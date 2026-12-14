using PaymentGateway.Core.Exceptions;

namespace PaymentGateway.Api;

internal static class WebAppExtensions
{
    public static IApplicationBuilder AddExceptionHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler(errorApp =>
        {
            errorApp.Run(async context =>
            {
                var exceptionFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
                var exception = exceptionFeature?.Error;
                
                if (exception is BankDependencyException)
                {
                    context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                    await context.Response.WriteAsync("Bank dependency unavailable.");
                    return;
                }
                
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("An unexpected error occurred.");
            });
        });

        return app;
    }
}