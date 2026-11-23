
using EduSpace.API.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EduSpace.API.Models
{
    public class Course
    {
        public int Id { get; set; }

        public int CategoryId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(220)]
        public string Alias { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ShortDescription { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string Image { get; set; } = string.Empty;

        public bool Available { get; set; } = true;

        public string? MetaKeywords { get; set; }

        public string? MetaDescription { get; set; }

        public string? MetaTitle { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<CourseProperty> Properties { get; set; } = new List<CourseProperty>();

        public ICollection<CourseImage> Images { get; set; } = new List<CourseImage>();

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}
