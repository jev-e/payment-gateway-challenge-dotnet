using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Models.Requests
{
    public sealed record BankPaymentRequest(PostPaymentRequest Request)
    {
        [JsonPropertyName("card_number")] public string CardNumber { get; } = $"{Request.CardNumber}";
        [JsonPropertyName("expiry_date")] public string ExpiryDate { get; } = $"{Request.ExpiryMonth}/{Request.ExpiryYear}";
        [JsonPropertyName("currency")] public string Currency { get; } = Request.Currency;
        [JsonPropertyName("amount")] public long Amount { get; } = Request.Amount;
        [JsonPropertyName("cvv")] public string Cvv { get; } = $"{Request.Cvv}";

    }
}
