using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Core.Models.Enums;

namespace PaymentGateway.Api.Validation;

internal static class MvcBuilderExtensions
{
    public static IMvcBuilder SetupValidation(this IMvcBuilder builder)
    {
        builder.ConfigureApiBehaviorOptions(options =>
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
                
                RejectedPaymentResponse response = new(PaymentStatus.Rejected, errors);

                return new BadRequestObjectResult(response);
            }
        );   

        return builder;
    }
}