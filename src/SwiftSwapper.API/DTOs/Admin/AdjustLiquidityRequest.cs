namespace SwiftSwapper.API.DTOs.Admin
{
    public class AdjustLiquidityRequest
    {
        public decimal NewBalance { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}