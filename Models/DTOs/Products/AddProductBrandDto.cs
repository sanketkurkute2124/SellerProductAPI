using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SellerProductAPI.Models.DTOs.Products;

public class AddProductBrandDto
{
    [Required, MaxLength(150)]
    public string BrandName { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Detail { get; set; } = string.Empty;

    [Required]
    public IFormFile Image { get; set; } = null!;

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }
}
