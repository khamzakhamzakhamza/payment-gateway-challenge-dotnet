using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

using NSubstitute;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Tests.Shared;
using PaymentGateway.Api.Validation;
using PaymentGateway.Core.Exceptions;
using PaymentGateway.Core.Models.Enums;
using PaymentGateway.Infrastructure.Bank.Models.Requests;
using PaymentGateway.Infrastructure.Bank.Models.Responses;

namespace PaymentGateway.Api.Tests.Integration;

public class PaymentsControllerTests(PaymentsControllerFixture fixture) : IClassFixture<PaymentsControllerFixture>
{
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

        fixture.BankClient
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BankPaymentResponse { Authorized = true });

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", request);
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>(_jsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal($"/api/Payments/{paymentResponse!.Id}", response.Headers.Location?.AbsolutePath);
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

        fixture.BankClient
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BankPaymentResponse { Authorized = false });

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", request);
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>(_jsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        AssertSuccessfulPaymentResponse(paymentResponse, request, PaymentStatus.Declined);
    }

    [Fact]
    public async Task PostPayment_SendsMappedRequestToBank()
    {
        // Arrange
        fixture.ResetMocks();

        var request = new PostPaymentRequestBuilder()
            .SetCardNumber("2222405343248877")
            .SetExpiryMonth(12)
            .SetExpiryYear(2030)
            .SetCvv("123")
            .Build();

        fixture.BankClient
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BankPaymentResponse { Authorized = true });

        // Act
        await fixture.Client.PostAsJsonAsync("/api/Payments", request);

        // Assert
        await fixture.BankClient.Received(1).PostPayment(
            Arg.Is<BankPaymentRequest>(x => 
                x.CardNumber == "2222405343248877" 
                && x.ExpiryDate == "12/2030" 
                && x.Cvv == "123"
                && x.Currency == request.Currency
                && x.Amount == request.Amount),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PostPayment_ThenGetPayment_ReturnsThePersistedPayment()
    {
        // Arrange
        fixture.ResetMocks();

        var request = new PostPaymentRequestBuilder().Build();

        fixture.BankClient
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BankPaymentResponse { Authorized = true });

        var postResponse = await fixture.Client.PostAsJsonAsync("/api/Payments", request);
        var posted = await postResponse.Content.ReadFromJsonAsync<PostPaymentResponse>(_jsonOptions);

        // Act
        var getResponse = await fixture.Client.GetAsync($"/api/Payments/{posted!.Id}");
        var retrieved = await getResponse.Content.ReadFromJsonAsync<GetPaymentResponse>(_jsonOptions);

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.NotNull(retrieved);
        Assert.Equal(posted.Id, retrieved!.Id);
        Assert.Equal(PaymentStatus.Authorized, retrieved.Status);
        Assert.Equal(request.CardNumber[^4..], retrieved.CardNumberLastFour);
        Assert.Equal(request.ExpiryMonth, retrieved.ExpiryMonth);
        Assert.Equal(request.ExpiryYear, retrieved.ExpiryYear);
        Assert.Equal(request.Currency, retrieved.Currency);
        Assert.Equal(request.Amount, retrieved.Amount);
    }

    [Fact]
    public async Task Returns503_WhenBankIsUnavailable()
    {
        // Arrange
        fixture.ResetMocks();

        fixture.BankClient
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns<BankPaymentResponse>(_ => throw new HttpRequestException("Bank unavailable"));

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", new PostPaymentRequestBuilder().Build());

        // Assert
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Returns503_WhenBankReturnsServerError()
    {
        // Arrange
        fixture.ResetMocks();

        fixture.BankClient
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns<BankPaymentResponse>(_ => throw new BankDependencyException("The bank returned 503."));

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", new PostPaymentRequestBuilder().Build());

        // Assert
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Returns500_WhenBankRejectsTheRequest()
    {
        // Arrange
        fixture.ResetMocks();

        fixture.BankClient
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns<BankPaymentResponse>(_ => throw new BankRejectedRequestException("The bank rejected the request with 400."));

        // Act
        var response = await fixture.Client.PostAsJsonAsync("/api/Payments", new PostPaymentRequestBuilder().Build());

        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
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

        await fixture.BankClient.DidNotReceive()
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>());
    }
    
    [Theory]
    [InlineData("""{"cardNumber":"2222405343248877","expiryYear":2030,"currency":"GBP","amount":100,"cvv":"123"}""")]
    [InlineData("""{"cardNumber":"2222405343248877","expiryMonth":12,"currency":"GBP","amount":100,"cvv":"123"}""")]
    [InlineData("""{"cardNumber":"2222405343248877","expiryMonth":12,"expiryYear":2030,"currency":"GBP","cvv":"123"}""")]
    public async Task Returns400IfRequiredNumericFieldIsMissing(string json)
    {
        // Arrange
        fixture.ResetMocks();
        using var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await fixture.Client.PostAsync("/api/Payments", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await fixture.BankClient.DidNotReceive()
            .PostPayment(Arg.Any<BankPaymentRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Returns404IfPaymentNotFound()
    {
        // Arrange
        fixture.ResetMocks();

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
