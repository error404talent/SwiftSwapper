using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SwiftSwapper.API.DTOs;
using SwiftSwapper.API.DTOs.Orders;
using System.IO;

using SwiftSwapper.Core.Interfaces;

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

        public OrdersController(IOrderService orderService,
             IPaymentProofService paymentProofService)
        {
            _orderService = orderService;
            _paymentProofService = paymentProofService;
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
    }
}