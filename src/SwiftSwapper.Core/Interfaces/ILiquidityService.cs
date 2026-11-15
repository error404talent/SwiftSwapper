using SwiftSwapper.Core.Entities;

namespace SwiftSwapper.Core.Interfaces
{
    public interface ILiquidityService
    {

        Task<Liquidity> CreateLiquidityAsync(string currency);
        Task<List<Liquidity>> GetAllLiquidityAsync();

        Task<Liquidity?> GetLiquidityByCurrencyAsync(string currency);

        Task<List<LiquidityTransaction>> GetTransactionHistoryAsync(
            int liquidityId);

        Task<LiquidityTransaction> AddLiquidityAsync(
            string currency,
            decimal amount,
            string reason,
            string createdBy);

        Task<LiquidityTransaction> WithdrawLiquidityAsync(
            string currency,
            decimal amount,
            string reason,
            string createdBy);

        Task<LiquidityTransaction> AdjustLiquidityAsync(
            string currency,
            decimal newBalance,
            string reason,
            string createdBy);
    }
}