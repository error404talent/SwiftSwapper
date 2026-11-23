using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.DTOs
{
    public class CategoryDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        public string Alias { get; set; } = string.Empty;
    }
}