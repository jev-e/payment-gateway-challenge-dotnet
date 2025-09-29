namespace PaymentGateway.Api.Exceptions
{
    public sealed class PaymentGatewayBankException(string message) : Exception(message)
    {
    }
}
