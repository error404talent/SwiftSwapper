using SwiftSwapper.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwiftSwapper.Core.Interfaces
{
    public interface ICommissionRateService
    {
        Task<List<CommissionRate>> GetAllCommissionRatesAsync();

        Task<CommissionRate?> GetCommissionRateByIdAsync(int commissionId);

        Task<CommissionRate> CreateCommissionRateAsync(
            string bankName,
            string currency,
            decimal commissionPercentage,
            string updatedBy);

        Task<bool> UpdateCommissionRateAsync(
            int commissionId,
            decimal commissionPercentage,
            string updatedBy);

        Task<bool> SetCommissionRateStatusAsync(
            int commissionId,
            bool isActive,
            string updatedBy);
    }
}
