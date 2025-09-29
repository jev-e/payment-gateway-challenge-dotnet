using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services;

public sealed class PaymentsRepository(ILogger<PaymentsRepository> logger)
{
    public List<PostPaymentResponse> Payments = [];
    
    public void Add(PostPaymentResponse payment)
    {
        logger.LogInformation("Saving payment {id}", payment.Id);
        Payments.Add(payment);
    }

    public PostPaymentResponse Get(Guid id)
    {
        logger.LogInformation("Getting payment {id}", id);
        return Payments.FirstOrDefault(p => p.Id == id);
    }
}