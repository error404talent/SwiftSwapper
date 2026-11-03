namespace SwiftSwapper.Core.Entities
{
    public class RecipientPaymentMethod
    {
        public int RecipientId { get; set; }

        public string UserKey { get; set; } = string.Empty;

        public string RecipientName { get; set; } = string.Empty;

        public string PaymentMethod { get; set; } = string.Empty;

        public string BankName { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }

        public string? CardNumber { get; set; }

        public string? BankAccountNumber { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}