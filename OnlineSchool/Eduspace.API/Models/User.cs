using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EduSpace.API.Models.Identity;

namespace EduSpace.API.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string IdentityUserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLogin { get; set; }

        [ForeignKey(nameof(IdentityUserId))]
        public ApplicationUser IdentityUser { get; set; } = null!;

        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

        public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();

        public ICollection<UserAction> Actions { get; set; } = new List<UserAction>();

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}