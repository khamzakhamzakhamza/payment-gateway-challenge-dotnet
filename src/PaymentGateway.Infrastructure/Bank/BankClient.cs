using System.Net.Http.Json;

using PaymentGateway.Infrastructure.Bank.Models.Requests;
using PaymentGateway.Infrastructure.Bank.Models.Responses;

namespace PaymentGateway.Infrastructure.Bank;

internal class BankClient(HttpClient httpClient) : IBankClient
{
    public async Task<BankPaymentResponse> PostPayment(BankPaymentRequest paymentRequest, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("/payments", paymentRequest, cancellationToken);

        response.EnsureSuccessStatusCode();
        
        return await response.Content.ReadFromJsonAsync<BankPaymentResponse>(cancellationToken)
            ?? throw new InvalidOperationException("Bank response body was empty.");
    }
}