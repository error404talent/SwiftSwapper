using EduSpace.API.Data;
using EduSpace.API.DTOs;
using EduSpace.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/admin/courses")]
    [Authorize(Roles = "Admin")]
    public class AdminCoursesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminCoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse(CourseDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == model.CategoryId);

            if (!categoryExists)
                return BadRequest(new { message = "Category not found." });

            var course = new Course
            {
                Name = model.Name,
                Alias = model.Alias,
                CategoryId = model.CategoryId,
                ShortDescription = model.ShortDescription,
                Description = model.Description,
                Price = model.Price,
                Image = model.Image,
                Available = model.Available
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Course created successfully.",
                courseId = course.Id
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCourse(int id, CourseDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound(new { message = "Course not found." });

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == model.CategoryId);

            if (!categoryExists)
                return BadRequest(new { message = "Category not found." });

            course.Name = model.Name;
            course.Alias = model.Alias;
            course.CategoryId = model.CategoryId;
            course.ShortDescription = model.ShortDescription;
            course.Description = model.Description;
            course.Price = model.Price;
            course.Image = model.Image;
            course.Available = model.Available;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Course updated successfully."
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound(new { message = "Course not found." });

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Course deleted successfully."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Category)
                .OrderBy(c => c.Name)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Alias,
                    c.ShortDescription,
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