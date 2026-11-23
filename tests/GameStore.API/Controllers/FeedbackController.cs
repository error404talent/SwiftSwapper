
using GameStore.API.Data;
using GameStore.API.DTOs;
using GameStore.API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeedbackController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public FeedbackController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateFeedback(CreateFeedbackDto dto)
    {
        var token = Request.Headers["X-Session-Token"].ToString();

        if (string.IsNullOrWhiteSpace(token))
        {
            return Unauthorized(new { message = "Please log in first." });
        }

        var session = await _context.UserSessions
            .FirstOrDefaultAsync(s =>
                s.SessionToken == token &&
                s.ExpiresAt > DateTime.UtcNow);

        if (session == null)
        {
            return Unauthorized(new { message = "Invalid or expired session." });
        }

        var feedback = new Feedback
        {
            UserId = session.UserId,
            Subject = dto.Subject,
            Message = dto.Message,
            Rating = dto.Rating,
            Status = "new",
            CreatedAt = DateTime.UtcNow
        };

        _context.Feedback.Add(feedback);
        await _context.SaveChangesAsync();

        return Ok(new FeedbackResponseDto
        {
            Id = feedback.Id,
            Subject = feedback.Subject,
            Message = feedback.Message,
            Rating = feedback.Rating ?? 0,
            Status = feedback.Status,
            CreatedAt = feedback.CreatedAt
        });
    }
}
