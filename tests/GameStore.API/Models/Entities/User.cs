
using System.ComponentModel.DataAnnotations;

namespace GameStore.API.Models.Entities;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "user";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLogin { get; set; }

    // Navigation properties
    public ICollection<Feedback> Feedbacks { get; set; }
        = new List<Feedback>();

    public ICollection<UserSession> Sessions { get; set; }
        = new List<UserSession>();

    public ICollection<UserAction> Actions { get; set; }
        = new List<UserAction>();
}
