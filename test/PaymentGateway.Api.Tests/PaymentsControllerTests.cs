using System.Net;
using System.Net.Http.Json;

using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Api.Extensions;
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

        var paymentsRepository = new PaymentsRepository();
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

    //[Fact]
    //public async Task Returns200IfPaymentRequestValidAndAuthorized()
    //{
    //    // Arrange
    //    await using var container = new ContainerBuilder()
    //            .WithImage("bbyars/mountebank:2.8.1")
    //            .WithCommand($"--configfile test_bank_simulator.ejs --allowInjection")
    //            .WithPortBinding("2526", "2525")
    //            .WithPortBinding("8081", "8080")
    //            .Build();

    //    var webApplicationFactory = new WebApplicationFactory<PaymentsController>();
    //    var client = webApplicationFactory.WithWebHostBuilder(builder =>
    //    builder.ConfigureServices(services => ((ServiceCollection)services)
    //        .AddSingleton(new PaymentsRepository())
    //        .AddSingleton(new IsoCodeProvider(["GBP", "EUR", "USD"]))
    //        .AddSingleton<PaymentValidator>()
    //        .AddHttpClient<IPaymentProcessor, PaymentProcessor>(
    //        httpOpts => httpOpts.BaseAddress = new Uri("https://localhost:8081")
    //        )))
    //        .CreateClient();

    //    await container.StartAsync();

    //    // Act
    //    var response = await client.PostAsJsonAsync(
    //        $"/api/Payments",
    //        new PostPaymentRequest()
    //        {
    //            Amount = 1000,
    //            CardNumber = 123456789101112,
    //            Currency = "GBP",
    //            Cvv = 123,
    //            ExpiryMonth = (ushort)DateTime.UtcNow.Month,
    //            ExpiryYear = (ushort)DateTime.UtcNow.Year
    //        });

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    //}
}