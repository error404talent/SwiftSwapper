using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwiftSwapper.API.DTOs;
using SwiftSwapper.API.DTOs.Admin;
using SwiftSwapper.Core.Entities;
using SwiftSwapper.Core.Interfaces;
using SwiftSwapper.Infrastructure.Data;
using SwiftSwapper.Infrastructure.Identity;
using System.Security.Claims;


namespace SwiftSwapper.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notificationService;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ICommissionRateService commissionRateService,
            ILiquidityService liquidityService,
             INotificationService notificationService)
        {
            _context = context;
            _userManager = userManager;
            _commissionRateService = commissionRateService;
                _liquidityService = liquidityService;
            _notificationService = notificationService;
        }

        private readonly ICommissionRateService _commissionRateService;
        private readonly ILiquidityService _liquidityService;

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var customers = await _userManager.GetUsersInRoleAsync("Customer");

            var totalOrders = await _context.Orders.CountAsync();

            var pendingOrders = await _context.Orders
                .CountAsync(o => o.Status == "Pending");

            var processingOrders = await _context.Orders
                .CountAsync(o => o.Status == "Processing");

            var completedOrders = await _context.Orders
                .CountAsync(o => o.Status == "Completed");

            var cancelledOrders = await _context.Orders
                .CountAsync(o => o.Status == "Cancelled");

            var expiredOrders = await _context.Orders
                .CountAsync(o => o.Status == "Expired");

            var exchangedTotals = await _context.Orders
                .Where(o => o.Status == "Completed")
                .GroupBy(o => o.FromCurrency)
                .Select(g => new
                {
                    Currency = g.Key,
                    TotalAmount = g.Sum(o => o.AmountSent)
                })
                .ToListAsync();

            var commissionTotals = await _context.Orders
                .Where(o => o.Status == "Completed")
                .GroupBy(o => o.ToCurrency)
                .Select(g => new
                {
                    Currency = g.Key,
                    TotalCommission = g.Sum(o => o.CommissionAmount)
                })
                .ToListAsync();

            return Ok(new
            {
                TotalCustomers = customers.Count,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders,
                ProcessingOrders = processingOrders,
                CompletedOrders = completedOrders,
                CancelledOrders = cancelledOrders,
                ExpiredOrders = expiredOrders,
                ExchangedTotals = exchangedTotals,
                CommissionTotals = commissionTotals
            });
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _context.UserProfiles
                .Join(
                    _context.Users,
                    profile => profile.UserKey,
                    user => user.Id,
                    (profile, user) => new
                    {
                        profile.UserKey,
                        profile.PublicUserId,
                        profile.FirstName,
                        profile.Surname,
                        profile.Nationality,
                        profile.RegistrationDate,
                        profile.DailyLimitBWP,
                        profile.AccountStatus,
                        Email = user.Email
                    })
                .OrderBy(c => c.RegistrationDate)
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders([FromQuery] string? status)
        {
            var query = _context.Orders
                .Join(
                    _context.UserProfiles,
                    order => order.UserKey,
                    profile => profile.UserKey,
                    (order, profile) => new
                    {
                        order.OrderKey,
                        order.PublicOrderId,
                        order.UserKey,
                        profile.PublicUserId,
                        profile.FirstName,
                        profile.Surname,
                        order.CurrencyPair,
                        order.FromCurrency,
                        order.ToCurrency,
                        order.AmountSent,
                        order.ExchangeRate,
                        order.GrossPayout,
                        order.CommissionPercentage,
                        order.CommissionAmount,
                        order.FinalPayout,
                        order.CreatedAt,
                        order.Status
                    });

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return Ok(orders);
        }

        [HttpPut("orders/{publicOrderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(
    string publicOrderId,
    [FromBody] UpdateOrderStatusRequest request)
        {
            var allowedTransitions = new Dictionary<string, string[]>
            {
                ["Pending"] = new[] { "Processing", "Cancelled", "Expired" },
                ["Processing"] = new[] { "Completed", "Cancelled", "Expired" }
            };

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.PublicOrderId == publicOrderId);

            if (order == null)
            {
                return NotFound("Order not found.");
            }

            if (!allowedTransitions.TryGetValue(order.Status, out var nextStatuses) ||
                !nextStatuses.Contains(request.Status))
            {
                return BadRequest(
                    $"Cannot change order status from {order.Status} to {request.Status}.");
            }

            var previousStatus = order.Status;

            order.Status = request.Status;

            var history = new SwiftSwapper.Core.Entities.OrderStatusHistory
            {
                OrderKey = order.OrderKey,
                PreviousStatus = previousStatus,
                NewStatus = request.Status,
                ChangedAt = DateTime.UtcNow,
                ChangedBy = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Reason = request.Reason
            };

            _context.OrderStatusHistory.Add(history);

            await _context.SaveChangesAsync();

            await _notificationService.CreateNotificationAsync(
                  order.UserKey,
                 "OrderStatusChanged",
                  $"Your order {order.PublicOrderId} status has changed from {previousStatus} to {order.Status}.");

            return Ok(new
            {
                Message = "Order status updated successfully.",
                OrderId = order.PublicOrderId,
                PreviousStatus = previousStatus,
                NewStatus = order.Status
            });
        }

        [HttpPut("customers/{userKey}/status")]
        public async Task<IActionResult> UpdateCustomerStatus(
        string userKey,
         [FromBody] UpdateCustomerStatusRequest request)
        {
            if (request.Status != "Active" && request.Status != "Suspended")
            {
                return BadRequest("Status must be Active or Suspended.");
            }

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserKey == userKey);

            if (profile == null)
            {
                return NotFound("Customer not found.");
            }

            profile.AccountStatus = request.Status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Customer status updated successfully.",
                UserKey = profile.UserKey,
                Status = profile.AccountStatus
            });
        }

        [HttpPut("verifications/{verificationId}/status")]
        public async Task<IActionResult> UpdateVerificationStatus(
    int verificationId,
    [FromBody] UpdateVerificationStatusRequest request)
        {
            if (request.Status != "Approved" && request.Status != "Rejected")
            {
                return BadRequest("Status must be Approved or Rejected.");
            }

            if (request.Status == "Rejected" &&
                string.IsNullOrWhiteSpace(request.RejectionReason))
            {
                return BadRequest("A rejection reason is required.");
            }

            var verification = await _context.IdentityVerifications
                .FirstOrDefaultAsync(v => v.VerificationId == verificationId);

            if (verification == null)
            {
                return NotFound("Identity verification not found.");
            }

            if (verification.VerificationStatus != "Pending")
            {
                return BadRequest("Only Pending verifications can be reviewed.");
            }

            verification.VerificationStatus = request.Status;
            verification.ReviewedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
            verification.ReviewedAt = DateTime.UtcNow;
            verification.RejectionReason = request.Status == "Rejected"
                ? request.RejectionReason
                : null;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Identity verification reviewed successfully.",
                VerificationId = verification.VerificationId,
                Status = verification.VerificationStatus
            });
        }

        [HttpGet("exchange-rates")]
        public async Task<IActionResult> GetExchangeRates()
        {
            var rates = await _context.ExchangeRates
                .OrderByDescending(r => r.UpdatedAt)
                .Select(r => new
                {
                    r.RateRecordId,
                    r.CurrencyPair,
                    r.FromCurrency,
                    r.ToCurrency,
                    r.Rate,
                    r.UpdatedAt,
                    r.UpdatedBy,
                    r.IsActive
                })
                .ToListAsync();

            return Ok(rates);
        }

        [HttpPost("exchange-rates")]
        public async Task<IActionResult> CreateExchangeRate(
    [FromBody] CreateExchangeRateRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FromCurrency) ||
                string.IsNullOrWhiteSpace(request.ToCurrency))
            {
                return BadRequest("Both currencies are required.");
            }

            var fromCurrency = request.FromCurrency.Trim().ToUpperInvariant();
            var toCurrency = request.ToCurrency.Trim().ToUpperInvariant();

            if (fromCurrency == toCurrency)
                return BadRequest("Source and destination currencies must be different.");

            if (request.Rate <= 0)
                return BadRequest("Exchange rate must be greater than zero.");

            var currenciesAreActive =
                await _context.Currencies.AnyAsync(c =>
                    c.Code == fromCurrency && c.IsActive)
                && await _context.Currencies.AnyAsync(c =>
                    c.Code == toCurrency && c.IsActive);

            if (!currenciesAreActive)
                return BadRequest("One or both currencies are unavailable.");

            var currencyPair = fromCurrency + toCurrency;

            // Deactivate the previous active rate for this pair.
            var previousRates = await _context.ExchangeRates
                .Where(r => r.CurrencyPair == currencyPair && r.IsActive)
                .ToListAsync();

            foreach (var previousRate in previousRates)
            {
                previousRate.IsActive = false;
            }

            var newRate = new SwiftSwapper.Core.Entities.ExchangeRate
            {
                CurrencyPair = currencyPair,
                FromCurrency = fromCurrency,
                ToCurrency = toCurrency,
                Rate = request.Rate,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier),
                IsActive = true
            };

            _context.ExchangeRates.Add(newRate);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Exchange rate created successfully.",
                newRate.RateRecordId,
                newRate.CurrencyPair,
                newRate.Rate,
                newRate.UpdatedAt,
                newRate.IsActive
            });
        }

        [HttpGet("commission-rates")]
        public async Task<IActionResult> GetCommissionRates()
        {
            var rates = await _commissionRateService.GetAllCommissionRatesAsync();

            return Ok(rates.Select(c => new
            {
                c.CommissionId,
                c.BankName,
                c.Currency,
                c.CommissionPercentage,
                c.UpdatedAt,
                c.UpdatedBy,
                c.IsActive
            }));
        }

        [HttpGet("commission-rates/{commissionId}")]
        public async Task<IActionResult> GetCommissionRate(int commissionId)
        {
            var rate = await _commissionRateService
                .GetCommissionRateByIdAsync(commissionId);

            if (rate == null)
                return NotFound("Commission rate not found.");

            return Ok(new
            {
                rate.CommissionId,
                rate.BankName,
                rate.Currency,
                rate.CommissionPercentage,
                rate.UpdatedAt,
                rate.UpdatedBy,
                rate.IsActive
            });
        }

        [HttpPost("commission-rates")]
        public async Task<IActionResult> CreateCommissionRate(
    [FromBody] CreateCommissionRateRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.BankName) ||
                string.IsNullOrWhiteSpace(request.Currency))
            {
                return BadRequest("Bank name and currency are required.");
            }

            var updatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(updatedBy))
                return Unauthorized();

            try
            {
                var rate = await _commissionRateService.CreateCommissionRateAsync(
                    request.BankName,
                    request.Currency,
                    request.CommissionPercentage,
                    updatedBy);

                return CreatedAtAction(
                    nameof(GetCommissionRate),
                    new { commissionId = rate.CommissionId },
                    new
                    {
                        Message = "Commission rate created successfully.",
                        rate.CommissionId,
                        rate.BankName,
                        rate.Currency,
                        rate.CommissionPercentage,
                        rate.UpdatedAt,
                        rate.UpdatedBy,
                        rate.IsActive
                    });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("commission-rates/{commissionId}")]
        public async Task<IActionResult> UpdateCommissionRate(
    int commissionId,
    [FromBody] UpdateCommissionRateRequest request)
        {
            var updatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(updatedBy))
                return Unauthorized();

            try
            {
                var updated = await _commissionRateService.UpdateCommissionRateAsync(
                    commissionId,
                    request.CommissionPercentage,
                    updatedBy);

                if (!updated)
                    return NotFound("Commission rate not found.");

                return Ok(new
                {
                    Message = "Commission rate updated successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("commission-rates/{commissionId}/status")]
        public async Task<IActionResult> UpdateCommissionRateStatus(
    int commissionId,
    [FromBody] UpdateCommissionRateStatusRequest request)
        {
            var updatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(updatedBy))
                return Unauthorized();

            try
            {
                var updated = await _commissionRateService.SetCommissionRateStatusAsync(
                    commissionId,
                    request.IsActive,
                    updatedBy);

                if (!updated)
                    return NotFound("Commission rate not found.");

                return Ok(new
                {
                    Message = "Commission rate status updated successfully.",
                    IsActive = request.IsActive
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("liquidity")]
        public async Task<IActionResult> GetLiquidity()
        {
            var liquidity = await _liquidityService.GetAllLiquidityAsync();

            return Ok(liquidity);
        }

        [HttpGet("liquidity/{currency}")]
        public async Task<IActionResult> GetLiquidityByCurrency(string currency)
        {
            var liquidity = await _liquidityService
                .GetLiquidityByCurrencyAsync(currency);

            if (liquidity == null)
                return NotFound("Liquidity record not found.");

            return Ok(liquidity);
        }

        [HttpGet("liquidity/{liquidityId}/transactions")]
        public async Task<IActionResult> GetLiquidityTransactions(int liquidityId)
        {
            var transactions = await _liquidityService
                .GetTransactionHistoryAsync(liquidityId);

            return Ok(transactions);
        }

        [HttpPost("liquidity")]
        public async Task<IActionResult> CreateLiquidity(
    CreateLiquidityRequest request)
        {
            try
            {
                var liquidity = await _liquidityService
                    .CreateLiquidityAsync(request.Currency);

                return Ok(liquidity);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("liquidity/deposit")]
        public async Task<IActionResult> AddLiquidity(
    CreateLiquidityTransactionRequest request)
        {
            try
            {
                var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(adminId))
                    return Unauthorized();

                var transaction = await _liquidityService.AddLiquidityAsync(
                    request.Currency,
                    request.Amount,
                    request.Reason,
                    adminId);

                return Ok(transaction);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("liquidity/withdraw")]
        public async Task<IActionResult> WithdrawLiquidity(
    CreateLiquidityTransactionRequest request)
        {
            try
            {
                var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(adminId))
                    return Unauthorized();

                var transaction = await _liquidityService.WithdrawLiquidityAsync(
                    request.Currency,
                    request.Amount,
                    request.Reason,
                    adminId);

                return Ok(transaction);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("liquidity/{currency}/adjust")]
        public async Task<IActionResult> AdjustLiquidity(
    string currency,
    AdjustLiquidityRequest request)
        {
            try
            {
                var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(adminId))
                    return Unauthorized();

                var transaction = await _liquidityService.AdjustLiquidityAsync(
                    currency,
                    request.NewBalance,
                    request.Reason,
                    adminId);

                return Ok(transaction);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("payment-proofs")]
        public async Task<IActionResult> GetPaymentProofs(
    [FromQuery] string status = "Pending")
        {
            var proofs = await (
                from proof in _context.PaymentProofs.AsNoTracking()
                join order in _context.Orders.AsNoTracking()
                    on proof.OrderKey equals order.OrderKey
                join file in _context.StoredFiles.AsNoTracking()
                    on proof.StoredFileId equals (int?)file.StoredFileId
                where proof.ReviewStatus == status && !file.IsDeleted
                orderby proof.SubmittedAt
                select new
                {
                    proof.ProofId,
                    order.PublicOrderId,
                    order.UserKey,
                    proof.TransactionReference,
                    proof.SubmittedAt,
                    proof.ReviewStatus,
                    file.OriginalFileName,
                    file.FileType,
                    file.FileSize
                }
            ).ToListAsync();

            return Ok(proofs);
        }

        [HttpGet("payment-proofs/{proofId}/file")]
        public async Task<IActionResult> GetPaymentProofFile(
    int proofId,
    [FromServices] IFileStorageService fileStorage)
        {
            var proof = await _context.PaymentProofs
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProofId == proofId);

            if (proof == null || proof.StoredFileId == null)
                return NotFound("Payment proof not found.");

            var file = await _context.StoredFiles
                .AsNoTracking()
                .FirstOrDefaultAsync(f =>
                    f.StoredFileId == proof.StoredFileId && !f.IsDeleted);

            if (file == null)
                return NotFound("Stored file not found.");

            var stream = await fileStorage.GetFileAsync(file.StorageReference);

            var contentType = file.FileType.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".pdf" => "application/pdf",
                _ => "application/octet-stream"
            };

            return File(stream, contentType, file.OriginalFileName);
        }
        [HttpPut("payment-proofs/{proofId}/review")]
        public async Task<IActionResult> ReviewPaymentProof(
            int proofId,
            ReviewPaymentProofRequest request)
        {
            var status = request.Status.Trim();

            if (status != "Approved" && status != "Rejected")
                return BadRequest("Status must be Approved or Rejected.");

            if (status == "Rejected" &&
                string.IsNullOrWhiteSpace(request.RejectionReason))
            {
                return BadRequest("A rejection reason is required.");
            }

            var proof = await _context.PaymentProofs
                .FirstOrDefaultAsync(p => p.ProofId == proofId);

            if (proof == null)
                return NotFound("Payment proof not found.");

            if (proof.ReviewStatus != "Pending")
                return BadRequest("Only pending payment proofs can be reviewed.");

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderKey == proof.OrderKey);

            if (order == null)
                return NotFound("Associated order not found.");

            if (status == "Approved" && order.Status != "Pending")
                return BadRequest("Only pending orders can be moved to Processing.");

            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var now = DateTime.UtcNow;

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            proof.ReviewStatus = status;
            proof.ReviewedBy = adminId;
            proof.ReviewedAt = now;
            proof.RejectionReason = status == "Rejected"
                ? request.RejectionReason!.Trim()
                : null;

            if (status == "Approved")
            {
                _context.OrderStatusHistory.Add(new OrderStatusHistory
                {
                    OrderKey = order.OrderKey,
                    PreviousStatus = order.Status,
                    NewStatus = "Processing",
                    ChangedAt = now,
                    ChangedBy = adminId,
                    Reason = "Payment proof approved."
                });

                order.Status = "Processing";
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            if (status == "Approved")
            {
                await _notificationService.CreateNotificationAsync(
                    order.UserKey,
                    "PaymentProofApproved",
                    $"Your payment proof for order {order.PublicOrderId} has been approved. Your order is now being processed.");
            }
            else
            {
                await _notificationService.CreateNotificationAsync(
                    order.UserKey,
                    "PaymentProofRejected",
                    $"Your payment proof for order {order.PublicOrderId} was rejected. Reason: {proof.RejectionReason}");
            }

            return Ok(new
            {
                message = $"Payment proof {status.ToLowerInvariant()} successfully.",
                proof.ProofId,
                proof.ReviewStatus,
                proof.ReviewedAt,
                order.PublicOrderId,
                order.Status
            });
        }

    }
}