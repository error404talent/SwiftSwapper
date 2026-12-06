
using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.Models
{
    public class CallbackRequest
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(12)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Topic { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public bool Consent { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "New";
    }
}
