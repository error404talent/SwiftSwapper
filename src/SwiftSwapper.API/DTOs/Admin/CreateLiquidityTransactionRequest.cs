namespace SwiftSwapper.API.DTOs.Admin
{
    public class CreateLiquidityTransactionRequest
    {
        public string Currency { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}