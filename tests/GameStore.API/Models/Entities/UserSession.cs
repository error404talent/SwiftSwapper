
using System.ComponentModel.DataAnnotations;

namespace GameStore.API.Models.Entities;

public class UserSession
{
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(500)]
    public string SessionToken { get; set; } = string.Empty;

    [MaxLength(45)]
    public string? IpAddress { get; set; }

    [MaxLength(500)]
    public string? UserAgent { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime ExpiresAt { get; set; }

    // Navigation property
    public User User { get; set; } = null!;
}
