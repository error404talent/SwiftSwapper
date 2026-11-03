namespace SwiftSwapper.Core.Entities
{
    public class ExchangeRate
    {
        public int RateRecordId { get; set; }

        public string CurrencyPair { get; set; } = "BWPRUB";

        public string FromCurrency { get; set; } = string.Empty;

        public string ToCurrency { get; set; } = string.Empty;

        public decimal Rate { get; set; }

        public DateTime UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public bool IsActive { get; set; } = true;
    }
}