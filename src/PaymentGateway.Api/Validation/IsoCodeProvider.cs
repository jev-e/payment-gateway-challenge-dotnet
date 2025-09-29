using System.Collections.Frozen;

namespace PaymentGateway.Api.Validation
{
    public sealed class IsoCodeProvider(string[] codes)
    {
        private readonly FrozenSet<string> _isoCodes = codes.ToFrozenSet();
        public bool IsValidIsoCode(string code)
        {
            return _isoCodes.Contains(code, StringComparer.InvariantCultureIgnoreCase);
        }
    }
}
