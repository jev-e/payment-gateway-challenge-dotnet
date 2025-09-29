using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController(ILogger<PaymentsController> logger, IPaymentProcessor paymentProcessor, PaymentValidator paymentValidator, PaymentsRepository paymentsRepository) : Controller
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PostPaymentResponse?>> GetPaymentAsync(Guid id, CancellationToken token)
    {
        var payment = paymentsRepository.Get(id);

        return payment is null ? new NotFoundResult() : new OkObjectResult(payment);
    }

    [HttpPost]
    public async Task<ActionResult<PostPaymentResponse?>> ProcessPaymentAsync(PostPaymentRequest request, CancellationToken token)
    {
        var validationResult = paymentValidator.Validate(request);
        if (!validationResult.Valid)
        {
            return new BadRequestObjectResult(validationResult.ToValidationProblemDetails(HttpContext.TraceIdentifier));
        }

        var response = await paymentProcessor.ProcessPaymentAsync(request, token);

        paymentsRepository.Add(response);

        return response.Status is PaymentStatus.Declined
            ? (ActionResult<PostPaymentResponse?>)BadRequest(response)
            : (ActionResult<PostPaymentResponse?>)Ok(response);
    }
}