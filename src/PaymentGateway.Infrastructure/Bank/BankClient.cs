using System.Net.Http.Json;

using PaymentGateway.Core.Exceptions;
using PaymentGateway.Infrastructure.Bank.Models.Requests;
using PaymentGateway.Infrastructure.Bank.Models.Responses;

namespace PaymentGateway.Infrastructure.Bank;

internal class BankClient(HttpClient httpClient) : IBankClient
{
    public async Task<BankPaymentResponse> PostPayment(BankPaymentRequest paymentRequest, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("/payments", paymentRequest, cancellationToken);

        if ((int)response.StatusCode >= 500)
        {
            throw new BankDependencyException($"The bank returned {(int)response.StatusCode}.");
        }

        if (!response.IsSuccessStatusCode)
        {
            throw new BankRejectedRequestException($"The bank rejected the request with {(int)response.StatusCode}.");
        }
        
        return await response.Content.ReadFromJsonAsync<BankPaymentResponse>(cancellationToken)
            ?? throw new InvalidOperationException("Bank response body was empty.");
    }
}
