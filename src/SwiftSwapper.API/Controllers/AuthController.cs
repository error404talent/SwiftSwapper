
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SwiftSwapper.API.DTOs.Auth;
using SwiftSwapper.API.Services.Auth;
using SwiftSwapper.Core.Entities;
using SwiftSwapper.Infrastructure.Data;
using SwiftSwapper.Infrastructure.Identity;
using System.Security.Cryptography;

using System.Globalization;

namespace SwiftSwapper.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _db;
        private readonly JwtTokenService _jwtTokenService;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext db,
            JwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _db = db;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) ||
                string.IsNullOrWhiteSpace(request.Surname) ||
                string.IsNullOrWhiteSpace(request.Nationality))
            {
                return BadRequest("All profile fields are required.");
            }

            request.Nationality = request.Nationality.Trim().ToUpperInvariant();

            if (request.Nationality.Length != 2 ||
                !request.Nationality.All(char.IsLetter))
            {
                return BadRequest("Invalid country code.");
            }

            try
            {
                var region = new RegionInfo(request.Nationality);

                if (region.TwoLetterISORegionName != request.Nationality)
                {
                    return BadRequest("Invalid country code.");
                }
            }
            catch (ArgumentException)
            {
                return BadRequest("Invalid country code.");
            }

            await using var transaction =
                await _db.Database.BeginTransactionAsync();

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email
            };

            var result = await _userManager.CreateAsync(
                user, request.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            var profile = new UserProfile
            {
                UserKey = user.Id,
                PublicUserId = await GeneratePublicUserIdAsync(request.Nationality),
                FirstName = request.FirstName,
                Surname = request.Surname,
                Nationality = request.Nationality,
                RegistrationDate = DateTime.UtcNow,
                DailyLimitBWP = 10000m,
                AccountStatus = "Active"
            };

            _db.UserProfiles.Add(profile);

            _db.NotificationPreferences.Add(
                new NotificationPreference
                {
                    UserKey = user.Id,
                    WebsiteEnabled = true,
                    EmailEnabled = true,
                    TelegramEnabled = false
                });

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            var tokenResult = _jwtTokenService.GenerateToken(user);

            return Ok(new AuthResponse
            {
                Token = tokenResult.Token,
                ExpiresAt = tokenResult.ExpiresAt,
                UserId = user.Id,
                PublicUserId = profile.PublicUserId,
                Email = user.Email!
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(
                request.Email);

            if (user == null)
            {
                return Unauthorized("Invalid email or password.");
            }

            var result =
                await _signInManager.CheckPasswordSignInAsync(
                    user,
                    request.Password,
                    lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                return Unauthorized("Invalid email or password.");
            }

            var profile = await _db.UserProfiles
                .FirstOrDefaultAsync(p => p.UserKey == user.Id);

            if (profile == null)
            {
                return Unauthorized("Customer profile not found.");
            }

            var tokenResult = _jwtTokenService.GenerateToken(user);

            return Ok(new AuthResponse
            {
                Token = tokenResult.Token,
                ExpiresAt = tokenResult.ExpiresAt,
                UserId = user.Id,
                PublicUserId = profile.PublicUserId,
                Email = user.Email!
            });
        }

        private async Task<string> GeneratePublicUserIdAsync(string countryCode)
        {
            string publicId;

            do
            {
                int number = RandomNumberGenerator.GetInt32(0, 1000000);
                publicId = $"{countryCode.ToUpperInvariant()}{number:D6}";
            }
            while (await _db.UserProfiles.AnyAsync(
                p => p.PublicUserId == publicId));

            return publicId;
        }
    }
}
