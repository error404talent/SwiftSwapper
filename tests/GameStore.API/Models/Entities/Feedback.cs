
using System.ComponentModel.DataAnnotations;

namespace GameStore.API.Models.Entities;

public class Feedback
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [MinLength(10)]
    public string Message { get; set; } = string.Empty;

    [Range(1, 5)]
    public int? Rating { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "new";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public User User { get; set; } = null!;
}
