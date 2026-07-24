using System.ComponentModel.DataAnnotations;

namespace SellerProductAPI.Models.DTOs.Products;

public class AddProductDto
{
    [Required, MaxLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string ProductDescription { get; set; } = string.Empty;

    [Required, MinLength(1, ErrorMessage = "At least one brand must be provided.")]
    public List<AddProductBrandDto> Brands { get; set; } = new();
}
