namespace SwiftSwapper.Core.Entities
{
    public class Liquidity
    {
        public int LiquidityId { get; set; }

        public string Currency { get; set; } = string.Empty;

        public decimal AvailableBalance { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}