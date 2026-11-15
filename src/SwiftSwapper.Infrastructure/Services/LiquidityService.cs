using Microsoft.EntityFrameworkCore;
using SwiftSwapper.Core.Entities;
using SwiftSwapper.Core.Interfaces;
using SwiftSwapper.Infrastructure.Data;

namespace SwiftSwapper.Infrastructure.Services
{
    public class LiquidityService : ILiquidityService
    {
        private readonly ApplicationDbContext _context;

        public LiquidityService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Liquidity>> GetAllLiquidityAsync()
        {
            return await _context.Liquidity
                .OrderBy(l => l.Currency)
                .ToListAsync();
        }

        public async Task<Liquidity?> GetLiquidityByCurrencyAsync(string currency)
        {
            currency = currency.Trim().ToUpperInvariant();

            return await _context.Liquidity
                .FirstOrDefaultAsync(l => l.Currency == currency);
        }

        public async Task<List<LiquidityTransaction>> GetTransactionHistoryAsync(
            int liquidityId)
        {
            return await _context.LiquidityTransactions
                .Where(t => t.LiquidityId == liquidityId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<LiquidityTransaction> AddLiquidityAsync(
            string currency,
            decimal amount,
            string reason,
            string createdBy)
        {
            return await ChangeBalanceAsync(
                currency, amount, "Deposit", reason, createdBy);
        }

        public async Task<LiquidityTransaction> WithdrawLiquidityAsync(
            string currency,
            decimal amount,
            string reason,
            string createdBy)
        {
            return await ChangeBalanceAsync(
                currency, -amount, "Withdrawal", reason, createdBy);
        }

        public async Task<Liquidity> CreateLiquidityAsync(string currency)
        {
            currency = currency.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(currency))
                throw new InvalidOperationException("Currency is required.");

            var currencyIsActive = await _context.Currencies
                .AnyAsync(c => c.Code == currency && c.IsActive);

            if (!currencyIsActive)
                throw new InvalidOperationException("Currency is unavailable.");

            var existingLiquidity = await _context.Liquidity
                .AnyAsync(l => l.Currency == currency);

            if (existingLiquidity)
                throw new InvalidOperationException(
                    "Liquidity record already exists for this currency.");

            var liquidity = new Liquidity
            {
                Currency = currency,
                AvailableBalance = 0,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Liquidity.Add(liquidity);
            await _context.SaveChangesAsync();

            return liquidity;
        }

        public async Task<LiquidityTransaction> AdjustLiquidityAsync(
            string currency,
            decimal newBalance,
            string reason,
            string createdBy)
        {
            currency = currency.Trim().ToUpperInvariant();

            if (newBalance < 0)
                throw new InvalidOperationException(
                    "Liquidity balance cannot be negative.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException(
                    "A reason is required for balance adjustments.");

            var liquidity = await _context.Liquidity
                .FirstOrDefaultAsync(l => l.Currency == currency);

            if (liquidity == null)
                throw new InvalidOperationException(
                    "Liquidity record not found.");

            var difference = newBalance - liquidity.AvailableBalance;

            if (difference == 0)
                throw new InvalidOperationException(
                    "The new balance is the same as the current balance.");

            return await ChangeBalanceAsync(
                currency, difference, "Adjustment", reason, createdBy);
        }

        private async Task<LiquidityTransaction> ChangeBalanceAsync(
            string currency,
            decimal amount,
            string transactionType,
            string reason,
            string createdBy)
        {
            currency = currency.Trim().ToUpperInvariant();

            if (amount == 0)
                throw new InvalidOperationException(
                    "Amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException(
                    "A reason is required.");

            if (string.IsNullOrWhiteSpace(createdBy))
                throw new InvalidOperationException(
                    "Administrator identity is required.");

            await using var dbTransaction =
                await _context.Database.BeginTransactionAsync();

            var liquidity = await _context.Liquidity
                .FirstOrDefaultAsync(l => l.Currency == currency);

            if (liquidity == null)
                throw new InvalidOperationException(
                    "Liquidity record not found.");

            var newBalance = liquidity.AvailableBalance + amount;

            if (newBalance < 0)
                throw new InvalidOperationException(
                    "Insufficient liquidity for this withdrawal.");

            liquidity.AvailableBalance = newBalance;
            liquidity.UpdatedAt = DateTime.UtcNow;

            var transaction = new LiquidityTransaction
            {
                LiquidityId = liquidity.LiquidityId,
                TransactionType = transactionType,
                Amount = Math.Abs(amount),
                Reason = reason.Trim(),
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            _context.LiquidityTransactions.Add(transaction);

            await _context.SaveChangesAsync();
            await dbTransaction.CommitAsync();

            return transaction;
        }
    }
}