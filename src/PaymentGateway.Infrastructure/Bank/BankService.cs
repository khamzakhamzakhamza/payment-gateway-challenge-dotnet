using PaymentGateway.Core;
using PaymentGateway.Core.Exceptions;
using PaymentGateway.Core.Models;
using PaymentGateway.Core.Models.Enums;
using PaymentGateway.Infrastructure.Bank.Models.Requests;
using PaymentGateway.Infrastructure.Bank.Models.Responses;

namespace PaymentGateway.Infrastructure.Bank;

internal class BankService(IBankClient bankClient) : IBankService
{
    public async Task MakePayment(PaymentAggregate payment, CancellationToken cancellationToken)
    {
        BankPaymentResponse response;

        try 
        {
            response = await bankClient.PostPayment(payment.ToBankRequest(), cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new BankDependencyException("The bank dependency failed.", ex);
        }

        payment.AuthorizationCode = Guid.TryParse(response.AuthorizationCode, out var authorizationCode)
            ? authorizationCode 
            : null;
        
        payment.Status = response.Authorized 
            ? PaymentStatus.Authorized 
            : PaymentStatus.Declined;
    }
}