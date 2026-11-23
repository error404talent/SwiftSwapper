
using System.ComponentModel.DataAnnotations;

namespace GameStore.API.Models.Entities;

public class Manufacturer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Website { get; set; }

    // Navigation property
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
