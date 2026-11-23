using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSpace.API.Models
{
    public class CourseProperty
    {
        public int Id { get; set; }

        public int CourseId { get; set; }

        [Required]
        [MaxLength(100)]
        public string PropertyName { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string PropertyValue { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? PropertyPrice { get; set; }

        public Course Course { get; set; } = null!;
    }
}