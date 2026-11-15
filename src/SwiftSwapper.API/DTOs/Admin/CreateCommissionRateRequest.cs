namespace SwiftSwapper.API.DTOs.Admin
{
    public class CreateCommissionRateRequest
    {
        public string BankName { get; set; } = string.Empty;

        public string Currency { get; set; } = string.Empty;

        public decimal CommissionPercentage { get; set; }
    }
}