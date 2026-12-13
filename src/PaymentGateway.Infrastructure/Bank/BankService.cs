using PaymentGateway.Core;
using PaymentGateway.Domain;
using PaymentGateway.Domain.Enums;
using PaymentGateway.Infrastructure.Bank.Models.Requests;

namespace PaymentGateway.Infrastructure.Bank;

internal class BankService(IBankClient bankClient) : IBankService
{
    public async Task MakePayment(PaymentAggregate payment, CancellationToken cancellationToken)
    {
        var response = await bankClient.PostPayment(payment.ToBankRequest(), cancellationToken);
        
        payment.AuthorizationCode = Guid.TryParse(response.AuthorizationCode, out var authorizationCode)
            ? authorizationCode 
            : null;
        
        payment.Status = response.Authorized 
            ? PaymentStatus.Authorized 
            : PaymentStatus.Declined;
    }
}