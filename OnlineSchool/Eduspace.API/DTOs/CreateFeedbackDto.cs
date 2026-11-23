using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.DTOs
{
    public class CreateFeedbackDto
    {
        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MinLength(10)]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        [Range(1, 5)]
        public int Rating { get; set; }
    }
}