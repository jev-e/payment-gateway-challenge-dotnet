using Microsoft.Extensions.Logging;

using Moq;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Tests
{
    public class PaymentsRepositoryTests
    {
        [Fact]
        public void Get_GetPaymentById_ReturnsPayment()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<PaymentsRepository>>();
            var sut = new PaymentsRepository(loggerMock.Object);
            var id = Guid.NewGuid();
            var expectedPayment = new PostPaymentResponse() { Id = id, Amount = 100, CardNumberLastFour = "1234", Currency = "GBP", ExpiryMonth = 1, ExpiryYear = 2020, Status = PaymentStatus.Authorized };
            sut.Add(expectedPayment);

            // Act
            var result = sut.Get(id);

            // Assert
            Assert.Same(expectedPayment, result);
        }

        [Fact]
        public void Get_GetNonExistantPaymentById_ReturnsNull()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<PaymentsRepository>>();
            var sut = new PaymentsRepository(loggerMock.Object);

            // Act
            var result = sut.Get(Guid.NewGuid());

            // Assert
            Assert.Null(result);
        }
    }
}
