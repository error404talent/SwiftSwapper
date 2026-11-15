using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SwiftSwapper.API.DTOs;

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

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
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
    }
}