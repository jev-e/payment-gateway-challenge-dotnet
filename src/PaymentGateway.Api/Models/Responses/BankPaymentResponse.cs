using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Models.Responses
{
    /// <summary>
    /// Bank payment response.
    /// </summary>
    public sealed class BankPaymentResponse
    {
        [JsonPropertyName("authorized")]
        public bool Authorized { get; set; }

        [JsonPropertyName("authorization_code")]
        public required string AuthorizationCode { get; set; }
    }
}