namespace SwiftSwapper.API.DTOs.Admin
{
    public class CreateExchangeRateRequest
    {
        public string FromCurrency { get; set; } = string.Empty;
        public string ToCurrency { get; set; } = string.Empty;
        public decimal Rate { get; set; }
    }
}
