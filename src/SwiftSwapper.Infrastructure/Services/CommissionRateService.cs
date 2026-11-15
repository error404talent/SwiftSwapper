using SwiftSwapper.Core.Entities;
using SwiftSwapper.Core.Interfaces;
using SwiftSwapper.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace SwiftSwapper.Infrastructure.Services
{
    public class CommissionRateService : ICommissionRateService
    {
        private readonly ApplicationDbContext _context;

        public CommissionRateService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CommissionRate>> GetAllCommissionRatesAsync()
        {
            return await _context.CommissionRates
                .OrderBy(c => c.BankName)
                .ThenBy(c => c.Currency)
                .ToListAsync();
        }

        public async Task<CommissionRate?> GetCommissionRateByIdAsync(int commissionId)
        {
            return await _context.CommissionRates
                .FirstOrDefaultAsync(c => c.CommissionId == commissionId);
        }

        public async Task<CommissionRate> CreateCommissionRateAsync(
            string bankName,
            string currency,
            decimal commissionPercentage,
            string updatedBy)
        {
            bankName = bankName.Trim();
            currency = currency.Trim().ToUpperInvariant();
         

            if (string.IsNullOrWhiteSpace(bankName))
                throw new InvalidOperationException("Bank name is required.");

            if (commissionPercentage < 0 || commissionPercentage >= 100)
                throw new InvalidOperationException(
                    "Commission percentage must be at least 0 and less than 100.");

            var currencyIsActive = await _context.Currencies
                .AnyAsync(c => c.Code == currency && c.IsActive);

            if (!currencyIsActive)
                throw new InvalidOperationException("Currency is unavailable.");

            var existingActiveRule = await _context.CommissionRates
                .AnyAsync(c => c.BankName == bankName
                               && c.Currency == currency
                               && c.IsActive);

            if (existingActiveRule)
                throw new InvalidOperationException(
                    "An active commission rule already exists for this bank and currency.");

            var commissionRate = new CommissionRate
            {
                BankName = bankName,
                Currency = currency,
                CommissionPercentage = commissionPercentage,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = updatedBy,
                IsActive = true
            };

            _context.CommissionRates.Add(commissionRate);
            await _context.SaveChangesAsync();

            return commissionRate;
        }

        public async Task<bool> UpdateCommissionRateAsync(
            int commissionId,
            decimal commissionPercentage,
            string updatedBy)
        {
            if (commissionPercentage < 0 || commissionPercentage >= 100)
                throw new InvalidOperationException(
                    "Commission percentage must be at least 0 and less than 100.");

            var commissionRate = await _context.CommissionRates
                .FirstOrDefaultAsync(c => c.CommissionId == commissionId);

            if (commissionRate == null)
                return false;

            commissionRate.CommissionPercentage = commissionPercentage;
            commissionRate.UpdatedAt = DateTime.UtcNow;
            commissionRate.UpdatedBy = updatedBy;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> SetCommissionRateStatusAsync(
            int commissionId,
            bool isActive,
            string updatedBy)
        {
            var commissionRate = await _context.CommissionRates
                .FirstOrDefaultAsync(c => c.CommissionId == commissionId);

            if (commissionRate == null)
                return false;

            if (isActive)
            {
                var anotherActiveRule = await _context.CommissionRates
                    .AnyAsync(c => c.CommissionId != commissionId
                                   && c.BankName == commissionRate.BankName
                                   && c.Currency == commissionRate.Currency
                                   && c.IsActive);

                if (anotherActiveRule)
                    throw new InvalidOperationException(
                        "Another active commission rule already exists for this bank and currency.");
            }

            commissionRate.IsActive = isActive;
            commissionRate.UpdatedAt = DateTime.UtcNow;
            commissionRate.UpdatedBy = updatedBy;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}