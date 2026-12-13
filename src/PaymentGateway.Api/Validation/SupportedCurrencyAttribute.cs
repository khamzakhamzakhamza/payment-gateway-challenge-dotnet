using System.ComponentModel.DataAnnotations;

namespace PaymentGateway.Api.Validation;

public class SupportedCurrencyAttribute : ValidationAttribute
{
    // In a real application, this data would likely come from dynamic storage
    // so the allowed currencies could be updated without changing the code.
    private static readonly HashSet<string> SupportedCurrencies =
    [
        "GBP",
        "USD",
        "EUR"
    ];

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        => value is not string currency || string.IsNullOrWhiteSpace(currency)
            ? new ValidationResult("Currency is required.", [validationContext.MemberName!])
            : !SupportedCurrencies.Contains(currency)
                ? new ValidationResult(
                    $"Currency must be one of: {string.Join(", ", SupportedCurrencies)}.", 
                    [validationContext.MemberName!])
                : ValidationResult.Success;
}