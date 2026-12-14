using System.ComponentModel.DataAnnotations;

using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Models.Requests;

public record PostPaymentRequest : IValidatableObject
{
    [StringLength(19, MinimumLength = 14)]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "Card number must contain digits only.")]
    public required string CardNumber { get; set; }
    [Range(1, 12)]
    public required int ExpiryMonth { get; set; }
    public required int ExpiryYear { get; set; }
    [StringLength(3, MinimumLength = 3)]
    [SupportedCurrency]
    public required string Currency { get; set; }
    [Range(1, int.MaxValue)]
    public required int Amount { get; set; }
    [StringLength(4, MinimumLength = 3)]
    [RegularExpression(@"^[0-9]+$", ErrorMessage = "CVV number must contain digits only.")]
    public required string Cvv { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var timeProvider = validationContext.GetService(typeof(TimeProvider)) is TimeProvider provider 
            ? provider 
            : TimeProvider.System;

        var now = timeProvider.GetUtcNow();

        if (ExpiryYear < now.Year ||
            (ExpiryYear == now.Year && ExpiryMonth < now.Month))
        {
            yield return new ValidationResult(
                "Expiry month and year must be in the future.",
                [ nameof(ExpiryMonth), nameof(ExpiryYear) ]);
        }
    }
}