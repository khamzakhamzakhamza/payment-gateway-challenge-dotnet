using PaymentGateway.Infrastructure.Bank.Models.Requests;
using PaymentGateway.Infrastructure.Bank.Models.Responses;

namespace PaymentGateway.Infrastructure.Bank;

internal interface IBankClient
{
    Task<BankPaymentResponse> PostPayment(BankPaymentRequest paymentRequest, CancellationToken cancellationToken);
}