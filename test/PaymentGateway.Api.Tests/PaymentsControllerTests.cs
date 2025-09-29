using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Moq;
using Moq.Protected;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Tests;

public class PaymentsControllerTests
{
    private readonly Random _random = new();

    [Fact]
    public async Task RetrievesAPaymentSuccessfully()
    {
        // Arrange
        var payment = new PostPaymentResponse
        {
            Id = Guid.NewGuid(),
            ExpiryYear = (ushort)_random.Next(2023, 2030),
            ExpiryMonth = (ushort)_random.Next(1, 12),
            Amount = _random.Next(1, 10000),
            CardNumberLastFour = Convert.ToString(_random.Next(1111, 9999)),
            Currency = "GBP"
        };

        var paymentsRepository = new PaymentsRepository(new LoggerFactory().CreateLogger<PaymentsRepository>());
        paymentsRepository.Add(payment);

        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => ((ServiceCollection)services)
                .AddSingleton(paymentsRepository)))
            .CreateClient();

        // Act
        var response = await client.GetAsync($"/api/Payments/{payment.Id}");
        var paymentResponse = await response.Content.ReadFromJsonAsync<PostPaymentResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(paymentResponse);
    }

    [Fact]
    public async Task Returns404IfPaymentNotFound()
    {
        // Arrange
        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.CreateClient();



        // Act
        var response = await client.GetAsync($"/api/Payments/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Returns200IfAuthorizedPaymentRequest()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage()
            {
                Content = new StringContent(
                    $$"""
                        {
                            "authorized": true,
                            "authorization_code" : "{{{Guid.NewGuid()}}}"
                        }
                        """)
            });

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri("https://test.checkout.debug") };

        var isoProvider = new IsoCodeProvider(["GBP", "USD", "EUR"]);
        var validator = new PaymentValidator(isoProvider);
        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => ((ServiceCollection)services)
                .AddSingleton<PaymentsRepository>()
                .AddSingleton(isoProvider)
                .AddSingleton<PaymentValidator>()
                .AddHttpClient<IPaymentProcessor, PaymentProcessor>(_ =>
                new PaymentProcessor(httpClient))
                ))
            .CreateClient();

        var expectedLastFour = "1113";

        var paymentRequest = new PostPaymentRequest()
        {
            Amount = 1000,
            CardNumber = 123456789101113,
            Currency = "GBP",
            Cvv = 123,
            ExpiryMonth = (ushort)DateTime.UtcNow.AddMonths(1).Month,
            ExpiryYear = (ushort)DateTime.UtcNow.Year
        };

        // Act
        var response = await client.PostAsJsonAsync($"/api/Payments", paymentRequest);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paymentResult = JsonSerializer.Deserialize<PostPaymentResponse>(
            await response.Content.ReadAsStringAsync(),
            new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

        Assert.NotNull(paymentResult);
        Assert.Equal(paymentRequest.Currency, paymentResult!.Currency);
        Assert.Equal(expectedLastFour, paymentResult.CardNumberLastFour);
        Assert.Equal(paymentRequest.Amount, paymentResult.Amount);
        Assert.Equal(paymentRequest.ExpiryMonth, paymentResult.ExpiryMonth);
        Assert.Equal(paymentRequest.ExpiryYear, paymentResult.ExpiryYear);
        Assert.Equal(PaymentStatus.Authorized, paymentResult.Status);
    }

    [Fact]
    public async Task Returns200IfUnathorizedPaymentRequest()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage()
            {
                Content = new StringContent(
                    $$"""
                        {
                            "authorized": false,
                            "authorization_code" : ""
                        }
                        """)
            });

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri("https://test.checkout.debug") };

        var isoProvider = new IsoCodeProvider(["GBP", "USD", "EUR"]);
        var validator = new PaymentValidator(isoProvider);
        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => ((ServiceCollection)services)
                .AddSingleton<PaymentsRepository>()
                .AddSingleton(isoProvider)
                .AddSingleton<PaymentValidator>()
                .AddHttpClient<IPaymentProcessor, PaymentProcessor>(_ =>
                new PaymentProcessor(httpClient))
                ))
            .CreateClient();

        var expectedLastFour = "1113";

        var paymentRequest = new PostPaymentRequest()
        {
            Amount = 1000,
            CardNumber = 123456789101113,
            Currency = "GBP",
            Cvv = 123,
            ExpiryMonth = (ushort)DateTime.UtcNow.AddMonths(1).Month,
            ExpiryYear = (ushort)DateTime.UtcNow.Year
        };

        // Act
        var response = await client.PostAsJsonAsync($"/api/Payments", paymentRequest);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var paymentResult = JsonSerializer.Deserialize<PostPaymentResponse>(
            await response.Content.ReadAsStringAsync(),
            new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

        Assert.NotNull(paymentResult);
        Assert.Equal(paymentRequest.Currency, paymentResult!.Currency);
        Assert.Equal(expectedLastFour, paymentResult.CardNumberLastFour);
        Assert.Equal(paymentRequest.Amount, paymentResult.Amount);
        Assert.Equal(paymentRequest.ExpiryMonth, paymentResult.ExpiryMonth);
        Assert.Equal(paymentRequest.ExpiryYear, paymentResult.ExpiryYear);
        Assert.Equal(PaymentStatus.Declined, paymentResult.Status);
    }

    [Fact]
    public async Task Returns400IfInvalidPropertyInPaymentRequest()
    {
        // Arrange
        var isoProvider = new IsoCodeProvider(["GBP", "USD", "EUR"]);
        var validator = new PaymentValidator(isoProvider);

        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => ((ServiceCollection)services)
                .AddSingleton(isoProvider)
                .AddSingleton<PaymentValidator>()))
            .CreateClient();

        var paymentRequest = new PostPaymentRequest()
        {
            Amount = 1000,
            CardNumber = 123456789101113,
            Currency = "GBP",
            Cvv = 12,
            ExpiryMonth = (ushort)DateTime.UtcNow.AddMonths(1).Month,
            ExpiryYear = (ushort)DateTime.UtcNow.Year
        };

        // Act
        var response = await client.PostAsJsonAsync($"/api/Payments", paymentRequest);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var paymentResult = JsonSerializer.Deserialize<PaymentValidationProblemDetails>(
            await response.Content.ReadAsStringAsync(),
            new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });

        Assert.NotNull(paymentResult);
        Assert.Equal(PaymentStatus.Rejected, paymentResult!.Status);
        Assert.Equal("CVV", paymentResult.InvalidProperties[0].Property);
    }


    [Fact]
    public async Task Returns400IfMissingProperty()
    {
        // Arrange
        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync(
            $"/api/Payments",
            new
            {
                Amount = 1000,
                CardNumber = 123456789101113,
                Cvv = 12,
                ExpiryMonth = (ushort)DateTime.UtcNow.AddMonths(1).Month,
                ExpiryYear = (ushort)DateTime.UtcNow.Year
            });

        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Returns502If503FromBank()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage()
            {
                StatusCode = HttpStatusCode.ServiceUnavailable,
            });

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri("https://test.checkout.debug") };

        var isoProvider = new IsoCodeProvider(["GBP", "USD", "EUR"]);
        var validator = new PaymentValidator(isoProvider);
        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => ((ServiceCollection)services)
                .AddSingleton<PaymentsRepository>()
                .AddSingleton(isoProvider)
                .AddSingleton<PaymentValidator>()
                .AddHttpClient<IPaymentProcessor, PaymentProcessor>(_ =>
                new PaymentProcessor(httpClient))
                ))
            .CreateClient();

        var paymentRequest = new PostPaymentRequest()
        {
            Amount = 1000,
            CardNumber = 123456789101113,
            Currency = "GBP",
            Cvv = 123,
            ExpiryMonth = (ushort)DateTime.UtcNow.AddMonths(1).Month,
            ExpiryYear = (ushort)DateTime.UtcNow.Year
        };

        // Act
        var response = await client.PostAsJsonAsync($"/api/Payments", paymentRequest);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
    }

    [Fact]
    public async Task Returns400If400FromBank()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();
        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage()
            {
                StatusCode = HttpStatusCode.BadRequest,
            });

        var httpClient = new HttpClient(handlerMock.Object) { BaseAddress = new Uri("https://test.checkout.debug") };

        var isoProvider = new IsoCodeProvider(["GBP", "USD", "EUR"]);
        var validator = new PaymentValidator(isoProvider);
        var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
        var client = webApplicationFactory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => ((ServiceCollection)services)
                .AddSingleton<PaymentsRepository>()
                .AddSingleton(isoProvider)
                .AddSingleton<PaymentValidator>()
                .AddHttpClient<IPaymentProcessor, PaymentProcessor>(_ =>
                new PaymentProcessor(httpClient))
                ))
            .CreateClient();

        var paymentRequest = new PostPaymentRequest()
        {
            Amount = 1000,
            CardNumber = 123456789101113,
            Currency = "GBP",
            Cvv = 123,
            ExpiryMonth = (ushort)DateTime.UtcNow.AddMonths(1).Month,
            ExpiryYear = (ushort)DateTime.UtcNow.Year
        };

        // Act
        var response = await client.PostAsJsonAsync($"/api/Payments", paymentRequest);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}