namespace PaymentGateway.Api.Validation
{
    public static class CardNumberObfuscation
    {
        public static string GetLastFourDigits(long cardNumber)
        {
            if (cardNumber < 999)
            {
                throw new ArgumentException(null, nameof(cardNumber));
            }

            var cardNumberStr = $"{cardNumber}";
            return cardNumberStr.Substring(cardNumberStr.Length - 4, 4);
        }
    }
}
