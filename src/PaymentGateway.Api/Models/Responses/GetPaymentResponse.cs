namespace PaymentGateway.Api.Models.Responses;

public class GetPaymentResponse
{
    public Guid Id { get; set; }
    public PaymentStatus Status { get; set; }
    public ushort CardNumberLastFour { get; set; }
    public ushort ExpiryMonth { get; set; }
    public ushort ExpiryYear { get; set; }
    public string Currency { get; set; }
    public long Amount { get; set; }
}