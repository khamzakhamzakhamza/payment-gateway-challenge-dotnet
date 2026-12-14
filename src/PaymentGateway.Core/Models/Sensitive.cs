namespace PaymentGateway.Core.Models;

public readonly record struct Sensitive(string Value)
{
    public override string ToString() => "***";
}
