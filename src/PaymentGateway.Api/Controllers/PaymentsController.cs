using Microsoft.AspNetCore.Mvc;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Core;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController(IPaymentService paymentService) : Controller
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetPaymentResponse?>> GetPaymentAsync(
        Guid id, 
        CancellationToken cancellationToken)
    {
        var payment = await paymentService.GetPayment(id, cancellationToken);
        
        return payment is not null 
            ? new OkObjectResult(payment.ToGetPaymentResponse()) 
            : new NotFoundResult();
    }

    [HttpPost]
    public async Task<ActionResult<PostPaymentResponse?>> PostPaymentAsync(
        PostPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var payment = request.ToPayment();

        await paymentService.CreatePayment(payment, cancellationToken);

        return new OkObjectResult(payment.ToPostPaymentResponse());
    }
}