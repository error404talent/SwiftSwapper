
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameStore.API.Models.Entities;

public class ProductProperty
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string PropertyName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string PropertyValue { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PropertyPrice { get; set; }

    // Navigation property
    public Product Product { get; set; } = null!;
}
