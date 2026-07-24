using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SellerProductAPI.Models.Entities;

public class ProductBrand
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Required, MaxLength(150)]
    public string BrandName { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Detail { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string ImagePath { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
}
