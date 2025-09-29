using System.Net;
using System.Text.Json;

using PaymentGateway.Api.Exceptions;
using PaymentGateway.Api.Models;
using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Validation;

namespace PaymentGateway.Api.Services
{
    public sealed class PaymentProcessorSettings
    {
        public required string BaseUrl { get; set; }
    }

    public sealed class PaymentProcessor(HttpClient httpClient) : IPaymentProcessor
    {
        public async Task<PostPaymentResponse> ProcessPaymentAsync(PostPaymentRequest request, CancellationToken token)
        {
            var httpResponse = await httpClient.PostAsJsonAsync(
                "/payments",
                new BankPaymentRequest(request),
                token);

            if (!httpResponse.IsSuccessStatusCode)
            {
                return httpResponse.StatusCode == HttpStatusCode.ServiceUnavailable
                    ? throw new PaymentGatewayBankException("Shopper bank was unavailable.")
                    : PostPaymentResponse(PaymentStatus.Rejected, request);
            }

            var bankResponse = JsonSerializer.Deserialize<BankPaymentResponse>(await httpResponse.Content.ReadAsStreamAsync(token));

            return PostPaymentResponse(bankResponse!.Authorized ? PaymentStatus.Authorized : PaymentStatus.Declined, request);
        }
        

        private static PostPaymentResponse PostPaymentResponse(PaymentStatus status, PostPaymentRequest request)
        {
            return new()
            {
                Status = status,
                CardNumberLastFour = CardNumberObfuscation.GetLastFourDigits(request.CardNumber),
                ExpiryMonth = request.ExpiryMonth,
                ExpiryYear = request.ExpiryYear,
                Currency = request.Currency,
                Amount = request.Amount,
            };
        }
    }
}
