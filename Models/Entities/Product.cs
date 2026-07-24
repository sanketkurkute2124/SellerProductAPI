using System.ComponentModel.DataAnnotations;

namespace SellerProductAPI.Models.Entities;

public class Product
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    public int SellerId { get; set; }
    public User? Seller { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ProductBrand> Brands { get; set; } = new List<ProductBrand>();
}
