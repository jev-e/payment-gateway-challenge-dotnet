using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Models.Responses
{
    public sealed record PaymentValidationProblemDetails(string Type, PaymentStatus Status, string Title, string Detail, string Instance, ValidationErrorDetail[] InvalidProperties)
    {
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PaymentStatus Status { get; set; } = Status;
    }

    public sealed record ValidationErrorDetail(string Property, string Detail);
}
