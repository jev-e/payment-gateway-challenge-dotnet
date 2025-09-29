using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;

namespace PaymentGateway.Api.Services
{
    public interface IPaymentProcessor
    {
        /// <summary>
        /// Process a payment via the shoppers bank.
        /// </summary>
        /// <param name="request"><see cref="PostPaymentRequest"/>.</param>
        /// <param name="token"><see cref="CancellationToken"/>.</param>
        public Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest request, CancellationToken token = default);
    }
}