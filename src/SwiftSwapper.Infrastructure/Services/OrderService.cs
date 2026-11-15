using SwiftSwapper.Core.Interfaces;
using SwiftSwapper.Core.Entities;
using SwiftSwapper.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


using System.Security.Cryptography;

namespace SwiftSwapper.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ExchangeOrder> CreateOrderAsync(
            string userKey,
            string fromCurrency,
            string toCurrency,
            decimal amountSent,
            int recipientId)
        {
            var userProfile = await _context.UserProfiles
               .FirstOrDefaultAsync(u => u.UserKey == userKey);

            if (userProfile == null || userProfile.AccountStatus != "Active")
                throw new InvalidOperationException("Customer account is inactive or not found.");

            if (amountSent <= 0)
                throw new InvalidOperationException("Amount must be greater than zero.");

            var isVerified = await _context.IdentityVerifications
                .AnyAsync(v => v.UserKey == userKey &&
                               v.VerificationStatus == "Approved");

            if (!isVerified)
                throw new InvalidOperationException("Identity verification must be approved.");

            var recipient = await _context.RecipientPaymentMethods
                .FirstOrDefaultAsync(r =>
                    r.RecipientId == recipientId &&
                    r.UserKey == userKey);

            if (recipient == null)
                throw new InvalidOperationException("Invalid recipient.");

            if (fromCurrency == toCurrency)
                throw new InvalidOperationException(
                    "Source and destination currencies must be different.");

            var currenciesAreActive = await _context.Currencies
                .AnyAsync(c => c.Code == fromCurrency && c.IsActive)
                && await _context.Currencies
                .AnyAsync(c => c.Code == toCurrency && c.IsActive);

            if (!currenciesAreActive)
                throw new InvalidOperationException(
                    "One or both currencies are unavailable.");

            var currencyPair = fromCurrency + toCurrency;

            var exchangeRate = await _context.ExchangeRates
                .Where(r => r.CurrencyPair == currencyPair
                            && r.FromCurrency == fromCurrency
                            && r.ToCurrency == toCurrency
                            && r.IsActive)
                .OrderByDescending(r => r.UpdatedAt)
                .FirstOrDefaultAsync();

            if (exchangeRate == null)
                throw new InvalidOperationException(
                    "No active exchange rate is available for this currency pair.");

            var commissionRate = await _context.CommissionRates
    .Where(c => c.BankName == recipient.BankName
                && c.Currency == toCurrency
                && c.IsActive)
    .OrderByDescending(c => c.UpdatedAt)
    .FirstOrDefaultAsync();

            if (commissionRate == null)
                throw new InvalidOperationException(
                    "No active commission rate is available for this recipient's bank.");

            var grossPayout = Math.Round(
    amountSent * exchangeRate.Rate, 2,
    MidpointRounding.AwayFromZero);

            var commissionPercentage = commissionRate.CommissionPercentage;

            var commissionAmount = Math.Round(
                grossPayout * commissionPercentage / 100, 2,
                MidpointRounding.AwayFromZero);

            var finalPayout = grossPayout - commissionAmount;

            if (finalPayout <= 0)
                throw new InvalidOperationException(
                    "The final payout must be greater than zero.");

            decimal limitAmountBWP;

            if (fromCurrency == "BWP")
            {
                limitAmountBWP = amountSent;
            }
            else if (toCurrency == "BWP")
            {
                limitAmountBWP = grossPayout;
            }
            else
            {
                throw new InvalidOperationException(
                    "Daily limit calculation is currently supported only for exchanges involving BWP.");
            }

            var today = DateTime.UtcNow.Date;

            var dailyExchangedAmount = await _context.Orders
                .Where(o => o.UserKey == userKey
                            && o.CreatedAt >= today
                            && o.CreatedAt < today.AddDays(1)
                            && o.Status != "Cancelled"
                            && o.Status != "Expired")
                .SumAsync(o => (decimal?)o.LimitAmountBWP) ?? 0m;

            if (dailyExchangedAmount + limitAmountBWP > userProfile.DailyLimitBWP)
                throw new InvalidOperationException(
                    "This order would exceed your daily exchange limit.");

            var liquidity = await _context.Liquidity
    .FirstOrDefaultAsync(l => l.Currency == toCurrency);

            if (liquidity == null)
                throw new InvalidOperationException(
                    "Liquidity is not configured for the payout currency.");

            if (liquidity.AvailableBalance < finalPayout)
                throw new InvalidOperationException(
                    "Insufficient liquidity to fulfil this order.");

            string publicOrderId;

            do
            {
                publicOrderId = RandomNumberGenerator
                    .GetInt32(10000, 100000)
                    .ToString();
            }
            while (await _context.Orders
                .AnyAsync(o => o.PublicOrderId == publicOrderId));

            var order = new ExchangeOrder
            {
                PublicOrderId = publicOrderId,
                UserKey = userKey,
                CurrencyPair = currencyPair,
                FromCurrency = fromCurrency,
                ToCurrency = toCurrency,
                AmountSent = amountSent,
                ExchangeRate = exchangeRate.Rate,
                GrossPayout = grossPayout,
                CommissionPercentage = commissionPercentage,
                CommissionAmount = commissionAmount,
                FinalPayout = finalPayout,
                CommissionId = commissionRate.CommissionId,
                RateRecordId = exchangeRate.RateRecordId,
                LimitAmountBWP = limitAmountBWP,
                CreatedAt = DateTime.UtcNow,
                Status = "Pending"
            };

            var recipientSnapshot = new OrderRecipientSnapshot
            {
                OrderKey = order.OrderKey,
                RecipientName = recipient.RecipientName,
                PaymentMethod = recipient.PaymentMethod,
                BankName = recipient.BankName,
                PhoneNumber = recipient.PhoneNumber,
                CardNumber = recipient.CardNumber,
                BankAccountNumber = recipient.BankAccountNumber
            };



            await using var transaction = await _context.Database.BeginTransactionAsync();

            // Reserve liquidity atomically
            var reserved = await _context.Liquidity
                .Where(l => l.LiquidityId == liquidity.LiquidityId
                            && l.AvailableBalance >= finalPayout)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        l => l.AvailableBalance,
                        l => l.AvailableBalance - finalPayout)
                    .SetProperty(l => l.UpdatedAt, DateTime.UtcNow));

            if (reserved == 0)
                throw new InvalidOperationException(
                    "Insufficient liquidity to fulfil this order.");

            // Save the order first to generate OrderKey
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Now assign the generated OrderKey to the snapshot
            recipientSnapshot.OrderKey = order.OrderKey;
            _context.OrderRecipientSnapshots.Add(recipientSnapshot);

            // Record the initial order status
            _context.OrderStatusHistory.Add(new OrderStatusHistory
            {
                OrderKey = order.OrderKey,
                PreviousStatus = null,
                NewStatus = "Pending",
                ChangedAt = DateTime.UtcNow,
                ChangedBy = userKey,
                Reason = "Order created"
            });

            // Record the liquidity reservation
            _context.LiquidityTransactions.Add(new LiquidityTransaction
            {
                LiquidityId = liquidity.LiquidityId,
                OrderKey = order.OrderKey,
                TransactionType = "Reserve",
                Amount = finalPayout,
                Reason = $"Liquidity reserved for order {publicOrderId}",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userKey
            });

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return order;
        }
    }
}