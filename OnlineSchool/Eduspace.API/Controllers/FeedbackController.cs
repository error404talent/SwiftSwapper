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
    public class FeedbackController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FeedbackController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateFeedback(CreateFeedbackDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var identityUserId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var userProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (userProfile == null)
                return NotFound(new { message = "User profile not found." });

            var feedback = new Feedback
            {
                UserId = userProfile.Id,
                Subject = model.Subject,
                Message = model.Message,
                Rating = model.Rating,
                Status = "New",
                CreatedAt = DateTime.UtcNow
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            _context.UserActions.Add(new EduSpace.API.Models.UserAction
            {
                UserId = userProfile.Id,
                Action = "Feedback submitted",
                Page = "/feedback",
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Feedback submitted successfully.",
                feedbackId = feedback.Id
            });
        }

        [Authorize]
        [HttpGet("my-feedback")]
        public async Task<IActionResult> GetMyFeedback()
        {
            var identityUserId = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var feedback = await _context.Feedbacks
                .Where(f => f.User.IdentityUserId == identityUserId)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    f.Id,
                    f.Subject,
                    f.Message,
                    f.Rating,
                    f.Status,
                    f.CreatedAt
                })
                .ToListAsync();

            return Ok(feedback);
        }
    }
}