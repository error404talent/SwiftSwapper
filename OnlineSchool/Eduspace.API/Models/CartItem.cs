using EduSpace.API.Models.Identity;
using System.ComponentModel.DataAnnotations;

namespace EduSpace.API.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        public int CourseId { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; } = null!;

        public Course Course { get; set; } = null!;
    }
}