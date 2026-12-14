using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Core.Models.Enums;

namespace PaymentGateway.Api.Tests.Shared;

public class PostPaymentResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private PaymentStatus _status = PaymentStatus.Authorized;
    private string _cardNumberLastFour = "1234";
    private int _expiryMonth = 12;
    private int _expiryYear = 2026;
    private string _currency = "GBP";
    private int _amount = 100;

    public PostPaymentResponseBuilder SetId(Guid id)
    {
        _id = id;
        return this;
    }

    public PostPaymentResponseBuilder SetStatus(PaymentStatus status)
    {
        _status = status;
        return this;
    }

    public PostPaymentResponseBuilder SetCardNumberLastFour(string cardNumberLastFour)
    {
        _cardNumberLastFour = cardNumberLastFour;
        return this;
    }

    public PostPaymentResponseBuilder SetExpiryMonth(int expiryMonth)
    {
        _expiryMonth = expiryMonth;
        return this;
    }

    public PostPaymentResponseBuilder SetExpiryYear(int expiryYear)
    {
        _expiryYear = expiryYear;
        return this;
    }

    public PostPaymentResponseBuilder SetCurrency(string currency)
    {
        _currency = currency;
        return this;
    }

    public PostPaymentResponseBuilder SetAmount(int amount)
    {
        _amount = amount;
        return this;
    }

    public PostPaymentResponse Build() => new()
    {
        Id = _id,
        Status = _status,
        CardNumberLastFour = _cardNumberLastFour,
        ExpiryMonth = _expiryMonth,
        ExpiryYear = _expiryYear,
        Currency = _currency,
        Amount = _amount
    };
}