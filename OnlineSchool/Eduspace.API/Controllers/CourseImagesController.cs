
using Microsoft.AspNetCore.Mvc;

namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/admin/course-images")]
    [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
    public class CourseImagesController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public CourseImagesController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Please select an image." });

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest(new { message = "Only JPG, PNG and WEBP images are allowed." });

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(new { message = "Image size cannot exceed 5 MB." });

            var imagesFolder = Path.Combine(_environment.WebRootPath, "images");

            Directory.CreateDirectory(imagesFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(imagesFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new
            {
                imageUrl = $"/images/{fileName}"
            });
        }
    }
}

