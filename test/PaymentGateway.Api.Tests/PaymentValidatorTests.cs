using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Tests
{
    public class PaymentValidatorTests
    {
        [Fact]
        public void Validate_GivenValidPayment_ReturnsNoErrors()
        {
            // Arrange
            var isoCodeProvider = new IsoCodeProvider(["GBP", "USD", "EUR"]);

            var paymentRequest = new PostPaymentRequest()
            {
                Cvv = 123,
                Currency = "GBP",
                ExpiryMonth = 9,
                ExpiryYear = 2027,
                CardNumber = 123456789101112,
                Amount = 1000,
            };

            var sut = new PaymentValidator(isoCodeProvider);

            // Act
            var result = sut.Validate(paymentRequest);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Valid);
        }

        [Theory]
        [InlineData(123, "GBP", 1, 2020, 123456789101112, new string[] { "Expiry Year", "Expiry Date" })]
        [InlineData(123, "GBP", 13, 2027, 123456789101112, new string[] { "Expiry Month" })]
        [InlineData(123, "GBP", 1, 27, 123456789101112, new string[] { "Expiry Year", "Expiry Date" })]
        [InlineData(123, "ABC", 1, 2027, 123456789101112, new string[] { "Currency" })]
        [InlineData(13, "GBP", 1, 2027, 123456789101112, new string[] { "CVV" })]
        [InlineData(12345, "GBP", 1, 2027, 123456789101112, new string[] { "CVV" })]
        [InlineData(123, "GBP", 1, 2027, 123, new string[] { "Card Number" })]
        [InlineData((ushort)default, "GBP", 1, 2027, 123, new string[] { "Card Number", "CVV" })]
        [InlineData((ushort)default, "ABC", 1, 2027, 123, new string[] { "Card Number", "CVV", "Currency" })]
        [InlineData((ushort)default, "ABC", 12, 2020, 123, new string[] { "Card Number", "CVV", "Currency", "Expiry Date", "Expiry Year" })]
        public void Validate_GivenInvalidPayment_ReturnsAppropriateErrors(ushort cvv, string currency, ushort month, ushort year, long cardNo, string[] expectedErrors)
        {
            // Arrange
            var isoCodeProvider = new IsoCodeProvider(["GBP", "USD", "EUR"]);

            var paymentRequest = new PostPaymentRequest()
            {
                Cvv = cvv,
                Currency = currency,
                ExpiryMonth = month,
                ExpiryYear = year,
                CardNumber = cardNo,
                Amount = 1000,
            };

            var sut = new PaymentValidator(isoCodeProvider);

            // Act
            var result = sut.Validate(paymentRequest);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.Valid);
            Assert.Equal(expectedErrors.Length, result.Errors.Length);
            foreach (var error in expectedErrors)
            {
                Assert.Contains(error, result.Errors.Select(x => x.Field));
            }
        }
    }
}
