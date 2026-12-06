
using EduSpace.API.Data;
using EduSpace.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduSpace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallbackRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CallbackRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateRequest(CallbackRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!request.Consent)
                return BadRequest("Consent is required.");

            request.Id = 0;
            request.CreatedAt = DateTime.UtcNow;
            request.Status = "New";

            _context.CallbackRequests.Add(request);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Your request has been submitted successfully.",
                id = request.Id
            });
        }
    }
}
