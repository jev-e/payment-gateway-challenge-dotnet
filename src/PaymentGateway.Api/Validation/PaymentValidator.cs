using PaymentGateway.Api.Models.Requests;

namespace PaymentGateway.Api.Validation
{
    public sealed record ValidationResult()
    {
        public ValidationResult(ValidationError[] errors) : this()
        {
            Errors = errors;
        }

        public bool Valid => Errors.Length == 0;
        public ValidationError[] Errors = [];
    }

    public sealed record ValidationError(string Field, string Message);

    public sealed class PaymentValidator(IsoCodeProvider codeProvider)
    {
        public ValidationResult Validate(PostPaymentRequest request)
        {
            List<ValidationError> errors = [];
            var cardLength = (int)Math.Floor(Math.Log10(request.CardNumber)) + 1;
            if (cardLength < 14 || cardLength > 19)
            {
                errors.Add(new("Card Number", "Card number must be between 14 - 19 digits."));
            }

            if (request.ExpiryMonth > 12 || request.ExpiryMonth == 0)
            {
                errors.Add(new("Expiry Month", "Month must be valid."));
            }

            if (request.ExpiryYear < DateTime.UtcNow.Year)
            {
                errors.Add(new("Expiry Year", "Expiry year must be in the future."));
            }

            if (request.ExpiryMonth <= 12 && request.ExpiryMonth > 0)
            {
                var date = new DateTime(request.ExpiryYear, request.ExpiryMonth, 01).AddMonths(1).AddDays(-1);
                if (date < DateTime.UtcNow)
                {
                    errors.Add(new("Expiry Date", "Expiry date must be in the future."));
                }

            }


            if (!codeProvider.IsValidIsoCode(request.Currency))
            {
                errors.Add(new("Currency", "Currency must be a supported ISO currency code."));
            }

            var cvvLength = (int)Math.Floor(Math.Log10(request.Cvv)) + 1;
            if (cvvLength < 3 || cvvLength > 4)
            {
                errors.Add(new("CVV", "CVV must be between 3-4 characters."));
            }
            return new([.. errors]);
        }
    }
}
