using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.DTOs
{
    public class CourseDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(220)]
        public string Alias { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        [MaxLength(500)]
        public string ShortDescription { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string Image { get; set; } = string.Empty;

        public bool Available { get; set; } = true;
    }
}