using EduSpace.API.Data;
using EduSpace.API.DTOs;
using EduSpace.API.Models;
using EduSpace.API.Models.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EduSpace.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        private async Task CreateSession(int userId)
        {
            var session = new UserSession
            {
                UserId = userId,
                SessionToken = Convert.ToBase64String(
                    RandomNumberGenerator.GetBytes(64)
                ),
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                UserAgent = Request.Headers.UserAgent.ToString(),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            _context.UserSessions.Add(session);
            await _context.SaveChangesAsync();
        }

        private async Task LogAction(int userId, string action, string? page = null)
        {
            var userAction = new UserAction
            {
                UserId = userId,
                Action = action,
                Page = page,
                CreatedAt = DateTime.UtcNow
            };

            _context.UserActions.Add(userAction);
            await _context.SaveChangesAsync();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
                return BadRequest(new { message = "Email is already registered." });

            var identityUser = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(
                identityUser,
                model.Password
            );

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await _userManager.AddToRoleAsync(identityUser, "Student");

            var userProfile = new User
            {
                IdentityUserId = identityUser.Id,
                Name = model.Name,
                CreatedAt = DateTime.UtcNow
            };

            _context.UserProfiles.Add(userProfile);
            await _context.SaveChangesAsync();

            await LogAction(userProfile.Id, "Registration", "/register");

            return Ok(new
            {
                message = "Registration successful."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
                return Unauthorized(new { message = "Invalid email or password." });

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (!result.Succeeded)
                return Unauthorized(new { message = "Invalid email or password." });

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == user.Id);

            if (profile != null)
            {
                profile.LastLogin = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            if (profile != null)
            {
                await LogAction(profile.Id, "Login", "/login");
            }

            if (profile != null)
            {
                await CreateSession(profile.Id);
            }

            return Ok(new
            {
                message = "Login successful."
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var identityUserId = _userManager.GetUserId(User);

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (profile != null)
            {
                var activeSessions = await _context.UserSessions
                    .Where(s => s.UserId == profile.Id && s.ExpiresAt > DateTime.UtcNow)
                    .ToListAsync();

                foreach (var session in activeSessions)
                {
                    session.ExpiresAt = DateTime.UtcNow;
                }

                await LogAction(profile.Id, "Logout", "/logout");
            }


            {
                await _signInManager.SignOutAsync();

                return Ok(new
                {
                    message = "Logout successful."
                });
            }
        }

        [Authorize]
        [HttpGet("sessions")]
        public async Task<IActionResult> GetSessions()
        {
            var identityUserId = _userManager.GetUserId(User);

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (profile == null)
                return NotFound(new { message = "Profile not found." });

            var sessions = await _context.UserSessions
                .Where(s => s.UserId == profile.Id)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new
                {
                    s.Id,
                    s.IpAddress,
                    s.UserAgent,
                    s.CreatedAt,
                    s.ExpiresAt,
                    IsActive = s.ExpiresAt > DateTime.UtcNow
                })
                .ToListAsync();

            return Ok(sessions);
        }

        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var identityUserId = _userManager.GetUserId(User);

            var profile = await _context.UserProfiles
                .Where(u => u.IdentityUserId == identityUserId)
                .Select(u => new ProfileDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.IdentityUser.Email!,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin
                })
                .FirstOrDefaultAsync();

            if (profile == null)
                return NotFound(new { message = "Profile not found." });

            return Ok(profile);
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var identityUserId = _userManager.GetUserId(User);

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(u => u.IdentityUserId == identityUserId);

            if (profile == null)
                return NotFound(new { message = "Profile not found." });

            profile.Name = model.Name;

            await _context.SaveChangesAsync();

            await LogAction(profile.Id, "Profile updated", "/profile");

            return Ok(new
            {
                message = "Profile updated successfully."
            });
        }

        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword
            );

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            var profile = await _context.UserProfiles
    .FirstOrDefaultAsync(u => u.IdentityUserId == user.Id);

            if (profile != null)
            {
                await LogAction(profile.Id, "Password changed", "/profile");
            }

            return Ok(new
            {
                message = "Password changed successfully."
            });
        }
    }
}