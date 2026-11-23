using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.Models
{
    public class CourseImage
    {
        public int Id { get; set; }

        public int CourseId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Image { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        public Course Course { get; set; } = null!;
    }
}