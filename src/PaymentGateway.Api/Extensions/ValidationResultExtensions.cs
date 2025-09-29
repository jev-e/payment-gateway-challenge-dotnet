using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Validation;

public static class ValidationResultExtensions
{
    public static PaymentValidationProblemDetails ToValidationProblemDetails(this ValidationResult result, string instance)
    {
        var validationDetails = result.Errors.Select(x => new ValidationErrorDetail(x.Field, x.Message)).ToArray();
        return new(
            "https://checkout.com/validation-error",
            PaymentStatus.Rejected,
            "Payment request was rejected.",
            "One or more properties were invalid.",
            $"/{instance}",
            validationDetails
            );
    }
}
