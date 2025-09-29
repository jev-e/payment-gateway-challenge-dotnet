using System.ComponentModel.DataAnnotations;

namespace PaymentGateway.Api.Models.Requests;

public sealed record PostPaymentRequest
{
    [Required]
    public required long CardNumber { get; set; }

    [Required]
    public required ushort ExpiryMonth { get; set; }

    [Required]
    public required ushort ExpiryYear { get; set; }

    [Required]
    public required string Currency { get; set; }

    [Required]
    public required long Amount { get; set; }

    [Required]
    public required ushort Cvv { get; set; }
}