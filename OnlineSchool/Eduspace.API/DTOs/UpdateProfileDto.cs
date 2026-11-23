using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.DTOs
{
    public class UpdateProfileDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
    }
}