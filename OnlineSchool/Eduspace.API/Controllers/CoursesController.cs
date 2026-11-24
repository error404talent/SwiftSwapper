using EduSpace.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses
                .Where(c => c.Available)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Alias,
                    c.ShortDescription,
                    c.Price,
                    c.Image,
                    Category = c.Category.Name
                })
                .ToListAsync();

            return Ok(courses);
        }
    }
}