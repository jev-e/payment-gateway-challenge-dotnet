using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Exceptions;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;
using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentsController(
    ILogger<PaymentsController> logger,
    IPaymentProcessor paymentProcessor,
    PaymentValidator paymentValidator,
    PaymentsRepository paymentsRepository) : Controller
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
        try
        {
            var validationResult = paymentValidator.Validate(request);
            if (!validationResult.Valid)
            {
                logger.LogInformation("Request {trace} failed validation with {errCount} error(s).", HttpContext.TraceIdentifier, validationResult.Errors.Length);
                return new BadRequestObjectResult(validationResult.ToValidationProblemDetails(HttpContext.TraceIdentifier));
            }

            var response = await paymentProcessor.ProcessPaymentAsync(request, token);

            if (response.Status == PaymentStatus.Rejected)
            {
                return BadRequest(response);
            }

            paymentsRepository.Add(response);

            logger.LogInformation("Returning payment response {id} | Status: {status}.", response.Id, response.Status);
            return Ok(response);
        } 
        catch (Exception e)
        {
            return e is PaymentGatewayBankException ? StatusCode(502) : StatusCode(500);
        }
    }
}