using EduSpace.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/admin/feedback")]
    [Authorize(Roles = "Admin")]
    public class AdminFeedbackController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminFeedbackController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllFeedback()
        {
            var feedback = await _context.Feedbacks
                .Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    f.Id,
                    f.Subject,
                    f.Message,
                    f.Rating,
                    f.Status,
                    f.CreatedAt,
                    UserName = f.User.Name
                })
                .ToListAsync();

            return Ok(feedback);
        }

        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateFeedbackStatus(
    int id,
    [FromQuery] string status)
        {
            var allowedStatuses = new[]
            {
        "New",
        "In Progress",
        "Resolved"
    };

            if (!allowedStatuses.Contains(status))
                return BadRequest(new { message = "Invalid feedback status." });

            var feedback = await _context.Feedbacks.FindAsync(id);

            if (feedback == null)
                return NotFound(new { message = "Feedback not found." });

            feedback.Status = status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Feedback status updated successfully."
            });
        }
    }
}