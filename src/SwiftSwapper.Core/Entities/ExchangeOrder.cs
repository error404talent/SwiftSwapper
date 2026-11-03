namespace SwiftSwapper.Core.Entities
{
    public class ExchangeOrder
    {
        public int OrderKey { get; set; }

        public string PublicOrderId { get; set; } = string.Empty;

        public string UserKey { get; set; } = string.Empty;

        public string CurrencyPair { get; set; } = "BWPRUB";

        public string FromCurrency { get; set; } = string.Empty;

        public string ToCurrency { get; set; } = string.Empty;

        public decimal AmountSent { get; set; }

        public decimal ExchangeRate { get; set; }

        public decimal GrossPayout { get; set; }

        public decimal CommissionPercentage { get; set; }

        public decimal CommissionAmount { get; set; }

        public decimal FinalPayout { get; set; }

        public int CommissionId { get; set; }

        public int RateRecordId { get; set; }

        public decimal LimitAmountBWP { get; set; }

        public DateTime CreatedAt { get; set; }

        public string Status { get; set; } = "Pending";
    }
}