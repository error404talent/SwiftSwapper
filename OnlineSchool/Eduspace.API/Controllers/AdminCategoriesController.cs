using EduSpace.API.Data;
using EduSpace.API.DTOs;
using EduSpace.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/admin/categories")]
    [Authorize(Roles = "Admin")]
    public class AdminCategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CategoryDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var aliasExists = await _context.Categories
                .AnyAsync(c => c.Alias == model.Alias);

            if (aliasExists)
                return BadRequest(new { message = "Category alias already exists." });

            var category = new Category
            {
                Name = model.Name,
                Alias = model.Alias
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Category created successfully.",
                categoryId = category.Id
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Alias,
                    CourseCount = c.Courses.Count()
                })
                .ToListAsync();

            return Ok(categories);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound(new { message = "Category not found." });

            var aliasExists = await _context.Categories
                .AnyAsync(c => c.Alias == model.Alias && c.Id != id);

            if (aliasExists)
                return BadRequest(new { message = "Category alias already exists." });

            category.Name = model.Name;
            category.Alias = model.Alias;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Category updated successfully."
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Courses)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new { message = "Category not found." });

            if (category.Courses.Any())
                return BadRequest(new
                {
                    message = "Cannot delete a category that contains courses."
                });

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Category deleted successfully."
            });
        }
    }
}