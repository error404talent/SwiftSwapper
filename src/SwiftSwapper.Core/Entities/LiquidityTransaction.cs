namespace SwiftSwapper.Core.Entities
{
    public class LiquidityTransaction
    {
        public int TransactionId { get; set; }

        public int LiquidityId { get; set; }

        public int? OrderKey  { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string? Reason { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? CreatedBy { get; set; }
    }
}