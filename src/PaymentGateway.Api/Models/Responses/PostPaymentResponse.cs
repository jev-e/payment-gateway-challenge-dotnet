using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Models.Responses;

public sealed class PostPaymentResponse
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [JsonConverter(typeof(JsonStringEnumConverter))] public PaymentStatus Status { get; set; }
    public required string CardNumberLastFour { get; set; }
    public ushort ExpiryMonth { get; set; }
    public ushort ExpiryYear { get; set; }
    public required string Currency { get; set; }
    public long Amount { get; set; }
}
