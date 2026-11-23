using EduSpace.API.Data;
using EduSpace.API.DTOs;
using EduSpace.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(AddCartItemDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var identityUserId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var userProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (userProfile == null)
                return NotFound(new { message = "User profile not found." });

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == model.CourseId && c.Available);

            if (course == null)
                return NotFound(new { message = "Course not found or unavailable." });

            var alreadyInCart = await _context.CartItems
                .AnyAsync(c => c.UserId == userProfile.Id &&
                               c.CourseId == model.CourseId);

            if (alreadyInCart)
                return BadRequest(new { message = "Course is already in your cart." });

            var cartItem = new CartItem
            {
                UserId = userProfile.Id,
                CourseId = model.CourseId,
                AddedAt = DateTime.UtcNow
            };

            _context.CartItems.Add(cartItem);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Course added to cart successfully.",
                cartItemId = cartItem.Id
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var identityUserId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var userProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (userProfile == null)
                return NotFound(new { message = "User profile not found." });

            var cart = await _context.CartItems
                .Where(c => c.UserId == userProfile.Id)
                .Include(c => c.Course)
                .Select(c => new
                {
                    c.Id,
                    CourseId = c.Course.Id,
                    CourseName = c.Course.Name,
                    c.Course.Price,
                    c.Course.Image,
                    c.AddedAt
                })
                .ToListAsync();

            return Ok(cart);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var identityUserId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var userProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (userProfile == null)
                return NotFound(new { message = "User profile not found." });

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id &&
                                          c.UserId == userProfile.Id);

            if (cartItem == null)
                return NotFound(new { message = "Cart item not found." });

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Course removed from cart successfully."
            });
        }
    }
}