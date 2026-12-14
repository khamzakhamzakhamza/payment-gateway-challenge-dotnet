using PaymentGateway.Core.Models.Enums;

namespace PaymentGateway.Api.Validation;

public record RejectedPaymentResponse(PaymentStatus Status, Dictionary<string, string[]> Errors);
