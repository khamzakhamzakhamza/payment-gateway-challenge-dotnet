using System.Text;

namespace PaymentGateway.Core.Models;

public record PaymentAggregate : Payment
{
    public required string CardNumber { get; init; }
    public required string Cvv { get; init; }
    public Guid? AuthorizationCode { get; set; }

    protected override bool PrintMembers(StringBuilder builder)
    {
        base.PrintMembers(builder);
        builder.Append($", AuthorizationCode = {AuthorizationCode}");
        return true;
    }
}