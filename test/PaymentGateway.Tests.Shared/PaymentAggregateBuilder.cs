using PaymentGateway.Core.Models;
using PaymentGateway.Core.Models.Enums;

namespace PaymentGateway.Tests.Shared;

public class PaymentAggregateBuilder
{
    private Guid _id = Guid.NewGuid();
    private PaymentStatus _status = PaymentStatus.Pending;
    private string _cardNumber = Random.Shared
        .NextInt64(100_000_000_000_00, 1_000_000_000_000_000_000)
        .ToString();
    private string _cardNumberLastFour = Random.Shared
        .NextInt64(1000, 10000)
        .ToString();
    private int _expiryMonth = 12;
    private int _expiryYear = 2026;
    private string _currency = "GBP";
    private int _amount = 100;
    private string _cvv = Random.Shared.Next(100, 10_000).ToString();
    public PaymentAggregateBuilder SetId(Guid id)
    {
        _id = id;
        return this;
    }
    public PaymentAggregateBuilder SetStatus(PaymentStatus status)
    {
        _status = status;
        return this;
    }
    public PaymentAggregateBuilder SetCardNumber(string cardNumber)
    {
        _cardNumber = cardNumber;
        return this;
    }
    public PaymentAggregateBuilder SetCardNumberLastFour(string cardNumberLastFour)
    {
        _cardNumberLastFour = cardNumberLastFour;
        return this;
    }
    public PaymentAggregateBuilder SetExpiryMonth(int expiryMonth)
    {
        _expiryMonth = expiryMonth;
        return this;
    }
    public PaymentAggregateBuilder SetExpiryYear(int expiryYear)
    {
        _expiryYear = expiryYear;
        return this;
    }
    public PaymentAggregateBuilder SetCurrency(string currency)
    {
        _currency = currency;
        return this;
    }
    public PaymentAggregateBuilder SetAmount(int amount)
    {
        _amount = amount;
        return this;
    }
    public PaymentAggregateBuilder SetCvv(string cvv)
    {
        _cvv = cvv;
        return this;
    }
    public PaymentAggregate Build() => new()
    {
        Id = _id,
        Status = _status,
        CardNumber = new Sensitive(_cardNumber),
        CardNumberLastFour = _cardNumberLastFour,
        ExpiryMonth = _expiryMonth,
        ExpiryYear = _expiryYear,
        Currency = _currency,
        Amount = _amount,
        Cvv = new Sensitive(_cvv)
    };
}