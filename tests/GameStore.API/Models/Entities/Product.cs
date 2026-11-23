
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameStore.API.Models.Entities;

public class Product
{
    public int Id { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Alias { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [MaxLength(500)]
    public string? Image { get; set; }

    public bool Available { get; set; } = true;

    public string? MetaKeywords { get; set; }

    public string? MetaDescription { get; set; }

    [MaxLength(200)]
    public string? MetaTitle { get; set; }

    // Navigation properties
    public Category Category { get; set; } = null!;

    public ICollection<ProductProperty> Properties { get; set; }
        = new List<ProductProperty>();

    public ICollection<ProductImage> Images { get; set; }
        = new List<ProductImage>();
}
