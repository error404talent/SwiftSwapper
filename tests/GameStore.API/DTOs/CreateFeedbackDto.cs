
using System.ComponentModel.DataAnnotations;

namespace GameStore.API.DTOs;

public class CreateFeedbackDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 10)]
    public string Message { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; }
}
