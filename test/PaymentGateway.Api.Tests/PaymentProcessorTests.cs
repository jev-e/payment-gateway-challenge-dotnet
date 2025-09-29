using Microsoft.Extensions.Logging;

using Moq;
using Moq.Protected;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests
{
    public class PaymentProcessorTests
    {

        [Fact]
        public async Task ProcessPaymentAsync_GetsAuthorizedResponse_ReturnsAuthorized()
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
            var loggerMock = new Mock<ILogger<PaymentProcessor>>();
            var sut = new PaymentProcessor(loggerMock.Object, httpClient);

            var request = new PostPaymentRequest()
            {
                Amount = 1000,
                CardNumber = 123456789101112,
                ExpiryMonth = 9,
                ExpiryYear = 27,
                Currency = "GBP",
                Cvv = 123,
            };

            // Act
            var result = await sut.ProcessPaymentAsync(request, default);

            // Asserts
            Assert.NotNull(result);
            Assert.Equal(PaymentStatus.Authorized, result.Status);
            Assert.Equal("1112", result.CardNumberLastFour);
        }

        [Fact]
        public async Task ProcessPaymentAsync_GetsUnauthorizedResponse_ReturnsDeclined()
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
            var loggerMock = new Mock<ILogger<PaymentProcessor>>();
            var sut = new PaymentProcessor(loggerMock.Object, httpClient);

            var request = new PostPaymentRequest()
            {
                Amount = 1000,
                CardNumber = 123456789101112,
                ExpiryMonth = 9,
                ExpiryYear = 27,
                Currency = "GBP",
                Cvv = 123,
            };

            // Act
            var result = await sut.ProcessPaymentAsync(request, default);

            // Asserts
            Assert.NotNull(result);
            Assert.Equal(PaymentStatus.Declined, result.Status);
            Assert.Equal("1112", result.CardNumberLastFour);
        }
    }
}
