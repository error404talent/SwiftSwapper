using EduSpace.API.Models.Identity;
using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.Models
{
    public class UserAction
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Page { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;
    }
}