using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Mvc;

using NSubstitute;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Tests.Shared;
using PaymentGateway.Api.Validation;
using PaymentGateway.Core.Models;
using PaymentGateway.Core.Models.Enums;
using PaymentGateway.Tests.Shared;

namespace PaymentGateway.Api.Tests.Integration;

public class PaymentsControllerTests(PaymentsControllerFixture fixture) : IClassFixture<PaymentsControllerFixture>
{
    private readonly Random _random = new();
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task PostsPaymentSuccessfully_WhenBankAuthorizesPayment()
    {
        // Arrange
        fixture.ResetMocks();

        var request = new PostPaymentRequestBuilder()
            .SetCardNumber("2222405343248877")
            .Build();

        fixture.BankService
            .MakePayment(Arg.Any<PaymentAggregate>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var payment = call.Arg<PaymentAggregate>();
                payment.Status = PaymentStatus.Authorized;
                payment.AuthorizationCode = Guid.NewGuid();
                return Task.CompletedTask;
            });

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", request);
        var tst = await response.Content.ReadAsStringAsync();
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>(_jsonOptions);

        // Assert
        AssertSuccessfulPaymentResponse(paymentResponse, request, PaymentStatus.Authorized);
    }

    [Fact]
    public async Task PostsPaymentSuccessfully_WhenBankDeclinesPayment()
    {
        // Arrange
        fixture.ResetMocks();

        var request = new PostPaymentRequestBuilder()
            .SetCardNumber("2222405343248878")
            .Build();

        fixture.BankService
            .MakePayment(Arg.Any<PaymentAggregate>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var payment = call.Arg<PaymentAggregate>();
                payment.Status = PaymentStatus.Declined;
                payment.AuthorizationCode = null;
                return Task.CompletedTask;
            });

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", request);
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>(_jsonOptions);

        // Assert
        AssertSuccessfulPaymentResponse(paymentResponse, request, PaymentStatus.Declined);
    }

    [Fact]
    public async Task PostPayment_WhenBankServiceThrows_DoesNotPersistPayment()
    {
        // Arrange
        fixture.ResetMocks();
        
        var request = new PostPaymentRequestBuilder().Build();
        fixture.BankService
            .When(x => x.MakePayment(Arg.Any<PaymentAggregate>(), Arg.Any<CancellationToken>()))
            .Do(_ => throw new HttpRequestException("Bank unavailable"));
        
        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", request);
        
        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        await fixture.DatabaseService.DidNotReceive()
            .PersistPayment(Arg.Any<PaymentAggregate>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns400IfPaymentRequestIsInvalid()
    {
        // Arrange
        fixture.ResetMocks();
        
        var request = new PostPaymentRequestBuilder()
            .SetExpiryMonth(13)
            .Build();

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", request);
        var problem = await response.Content.ReadFromJsonAsync<RejectedPaymentResponse>(_jsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(problem);
        Assert.Equal(PaymentStatus.Rejected, problem!.Status);
        Assert.Contains(nameof(PostPaymentRequest.ExpiryMonth), problem!.Errors.Keys);

        await fixture.BankService.DidNotReceive()
            .MakePayment(Arg.Any<PaymentAggregate>(), Arg.Any<CancellationToken>());
    }
    
    [Fact]
    public async Task RetrievesAPaymentSuccessfully()
    {
        // Arrange
        fixture.ResetMocks();

        var payment = new PaymentAggregateBuilder().Build();
        fixture.DatabaseService
            .RetrievePayment(payment.Id, Arg.Any<CancellationToken>())
            .Returns(payment);
        
        // Act
        var response = await fixture.Client.GetAsync($"/api/Payments/{payment.Id}");
        var paymentResponse = await response.Content.ReadFromJsonAsync<GetPaymentResponse>(_jsonOptions);
        
        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(paymentResponse);
        Assert.Equal(payment.Id, paymentResponse!.Id);
        Assert.Equal(payment.Status, paymentResponse.Status);
    }

    [Fact]
    public async Task Returns404IfPaymentNotFound()
    {
        // Act
        var response = await fixture.Client.GetAsync($"/api/Payments/{Guid.NewGuid()}");
        
        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static void AssertSuccessfulPaymentResponse(
    PostPaymentResponse? paymentResponse,
    PostPaymentRequest request,
    PaymentStatus expectedStatus)
    {
        Assert.NotNull(paymentResponse);
        Assert.Equal(expectedStatus, paymentResponse!.Status);
        Assert.Equal(request.CardNumber[^4..], paymentResponse.CardNumberLastFour);
    }
}