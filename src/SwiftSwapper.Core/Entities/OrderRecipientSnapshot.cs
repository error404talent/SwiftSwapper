namespace SwiftSwapper.Core.Entities
{
    public class OrderRecipientSnapshot
    {
        public int SnapshotId { get; set; }

        public int OrderKey { get; set; }

        public string RecipientName { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = string.Empty;

        public string BankName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? CardNumber { get; set; }

        public string? BankAccountNumber { get; set; }
    }
}