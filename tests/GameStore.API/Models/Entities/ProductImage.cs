
using System.ComponentModel.DataAnnotations;

namespace GameStore.API.Models.Entities;

public class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Image { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Title { get; set; }

    // Navigation property
    public Product Product { get; set; } = null!;
}
