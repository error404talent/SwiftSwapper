using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwiftSwapper.API.DTOs;
using SwiftSwapper.API.DTOs.Orders;
using SwiftSwapper.Core.Interfaces;
using SwiftSwapper.Infrastructure.Data;
using System.IO;
using System.Security.Claims;

namespace SwiftSwapper.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Customer")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IPaymentProofService _paymentProofService;
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService;

        public OrdersController(IOrderService orderService,
             IPaymentProofService paymentProofService,
             ApplicationDbContext context,
             INotificationService notificationService)
        {
            _orderService = orderService;
            _paymentProofService = paymentProofService;
            _context = context;
            _notificationService = notificationService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
        {
            var userKey = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userKey))
                return Unauthorized();
            try
            {
                var order = await _orderService.CreateOrderAsync(
                    userKey,
                    request.FromCurrency,
                    request.ToCurrency,
                    request.AmountSent,
                    request.RecipientId);

                await _notificationService.CreateNotificationAsync(
              userKey,
                  "OrderCreated",
                     $"Your order {order.PublicOrderId} has been created and is awaiting payment.");

                return Ok(new
                {
                    message = "Order created successfully.",
                    order
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }

        }

        [HttpPost("{publicOrderId}/payment-proof")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> SubmitPaymentProof(
    string publicOrderId,
    [FromForm] SubmitPaymentProofRequest request)
        {
            var userKey = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userKey))
                return Unauthorized();

            if (request.File == null || request.File.Length == 0)
                return BadRequest("A payment proof file is required.");

            try
            {
                using var fileStream = request.File.OpenReadStream();

                var proof = await _paymentProofService.SubmitPaymentProofAsync(
                    userKey,
                    publicOrderId,
                    fileStream,
                    request.File.FileName,
                    Path.GetExtension(request.File.FileName),
                    request.File.Length,
                    request.TransactionReference);

                return Ok(new
                {
                    Message = "Payment proof submitted successfully.",
                    proof.ProofId,
                    proof.OrderKey,
                    proof.SubmittedAt,
                    proof.ReviewStatus
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{publicOrderId}")]
        public async Task<IActionResult> GetOrderDetails(string publicOrderId)
        {
            var userKey = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userKey))
                return Unauthorized();

            var order = await _context.Orders
                .AsNoTracking()
                .FirstOrDefaultAsync(o =>
                    o.PublicOrderId == publicOrderId &&
                    o.UserKey == userKey);

            if (order == null)
                return NotFound(new { message = "Order not found." });

            var recipient = await _context.OrderRecipientSnapshots
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.OrderKey == order.OrderKey);

            var paymentProofs = await _context.PaymentProofs
                .AsNoTracking()
                .Where(p => p.OrderKey == order.OrderKey)
                .OrderByDescending(p => p.SubmittedAt)
                .Select(p => new
                {
                    p.ProofId,
                    p.TransactionReference,
                    p.SubmittedAt,
                    p.ReviewStatus,
                    p.RejectionReason
                })
                .ToListAsync();

            var statusHistory = await _context.OrderStatusHistory
                .AsNoTracking()
                .Where(h => h.OrderKey == order.OrderKey)
                .OrderBy(h => h.ChangedAt)
                .Select(h => new
                {
                    h.PreviousStatus,
                    h.NewStatus,
                    h.ChangedAt,
                    h.Reason
                })
                .ToListAsync();

            return Ok(new
            {
                order.PublicOrderId,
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
                order.Status,

                Recipient = recipient == null ? null : new
                {
                    recipient.RecipientName,
                    recipient.PaymentMethod,
                    recipient.BankName,
                    recipient.PhoneNumber,
                    recipient.CardNumber,
                    recipient.BankAccountNumber
                },

                PaymentProofs = paymentProofs,
                StatusHistory = statusHistory
            });
        }
    }
}