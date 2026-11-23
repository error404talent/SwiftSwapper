using EduSpace.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return BadRequest(new { message = "Search query is required." });

            var courses = await _context.Courses
                .Where(c => c.Name.Contains(q) || c.Description.Contains(q))
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Alias,
                    c.ShortDescription,
                    c.Description,
                    c.Price,
                    c.Image,
                    c.Available,
                    Category = c.Category.Name
                })
                .ToListAsync();

            return Ok(courses);
        }
    }
}