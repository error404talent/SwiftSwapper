using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.DTOs
{
    public class AddCartItemDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int CourseId { get; set; }
    }
}