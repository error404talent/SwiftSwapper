namespace SwiftSwapper.Core.Entities
{
    public class CommissionRate
    {
        public int CommissionId { get; set; }

        public string BankName { get; set; } = string.Empty;

        public string Currency { get; set; } = string.Empty;

        public decimal CommissionPercentage { get; set; }

        public DateTime UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public bool IsActive { get; set; } = true;
    }
}