using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Tests
{
    public class IsoCodeProviderTests
    {
        [Fact]
        public void IsValidIsoCode_ValidCode_ReturnsTrue()
        {
            // Arrange
            var sut = new IsoCodeProvider(["GBP"]);

            // Act, Assert
            Assert.True(sut.IsValidIsoCode("GBP"));
        }

        [Fact]
        public void IsValidIsoCode_InvalidCode_ReturnsFalse()
        {
            // Arrange
            var sut = new IsoCodeProvider(["GBP"]);

            // Act, Assert
            Assert.False(sut.IsValidIsoCode("EUR"));
        }
    }
}
