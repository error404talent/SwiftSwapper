using EduSpace.API.Models.Identity;
using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.Models
{
    public class UserSession
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(500)]
        public string SessionToken { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? IpAddress { get; set; }

        [MaxLength(500)]
        public string? UserAgent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public User User { get; set; } = null!;
    }
}