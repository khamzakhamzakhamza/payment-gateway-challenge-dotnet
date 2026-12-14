using System.Text.Json.Serialization;

namespace PaymentGateway.Infrastructure.Bank.Models.Responses;

internal record BankPaymentResponse
{
    [JsonPropertyName("authorized")]
    public required bool Authorized { get; init; }
}