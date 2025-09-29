using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Tests
{
    public class CardNumberObfuscationTests
    {
        [Fact]
        public void GetLastFourDigits_GivenCardNumber_ReturnsLastFour()
        {
            // Arrange
            var cardNo = 123456789101213;

            // Act
            var result = CardNumberObfuscation.GetLastFourDigits(cardNo);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1213", result);
        }

        [Fact]
        public void GetLastFourDigits_Given3Digits_ThrowsArgException()
        {
            // Arrange
            var cardNo = 123;

            // Act, Assert
            Assert.Throws<ArgumentException>(() => CardNumberObfuscation.GetLastFourDigits(cardNo));
        }

        [Fact]
        public void GetLastFourDigits_GivenAtLeast4Digits_DoesntThrowArgsException()
        {
            // Arrange
            var cardNo = 1000;

            // Act
            var result = CardNumberObfuscation.GetLastFourDigits(cardNo);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("1000", result);
        }
    }
}
