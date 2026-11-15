using SwiftSwapper.Core.Entities;

namespace SwiftSwapper.Core.Interfaces
{
    public interface IOrderService
    {
        Task<ExchangeOrder> CreateOrderAsync(
            string userKey,
            string fromCurrency,
            string toCurrency,
            decimal amountSent,
            int recipientId);
    }
}