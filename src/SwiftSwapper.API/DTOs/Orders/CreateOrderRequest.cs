namespace SwiftSwapper.API.DTOs
{
    public class CreateOrderRequest
    {
        public string FromCurrency { get; set; } = string.Empty;

        public string ToCurrency { get; set; } = string.Empty;

        public decimal AmountSent { get; set; }

        public int RecipientId { get; set; }
    }
}