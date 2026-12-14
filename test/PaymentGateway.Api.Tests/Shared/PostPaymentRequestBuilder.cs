using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Tests.Shared;

public class PostPaymentRequestBuilder
{
    private string _cardNumber = Random.Shared
        .NextInt64(100_000_000_000_00, 1_000_000_000_000_000_000)
        .ToString();
    private int _expiryMonth = 12;
    private int _expiryYear = DateTime.UtcNow.Year + 1;
    private string _currency = "GBP";
    private int _amount = 100;
    private string _cvv = Random.Shared.Next(100, 10_000).ToString();

    public PostPaymentRequestBuilder SetCardNumber(string cardNumber)
    {
        _cardNumber = cardNumber;
        return this;
    }

    public PostPaymentRequestBuilder SetExpiryMonth(int expiryMonth)
    {
        _expiryMonth = expiryMonth;
        return this;
    }
    public PostPaymentRequestBuilder SetExpiryYear(int expiryYear)
    {
        _expiryYear = expiryYear;
        return this;
    }
    public PostPaymentRequestBuilder SetCurrency(string currency)
    {
        _currency = currency;
        return this;
    }
    public PostPaymentRequestBuilder SetAmount(int amount)
    {
        _amount = amount;
        return this;
    }
    public PostPaymentRequestBuilder SetCvv(string cvv)
    {
        _cvv = cvv;
        return this;
    }

    public PostPaymentRequest Build() => new()
    {
        CardNumber = _cardNumber,
        ExpiryMonth = _expiryMonth,
        ExpiryYear = _expiryYear,
        Currency = _currency,
        Amount = _amount,
        Cvv = _cvv
    };
}