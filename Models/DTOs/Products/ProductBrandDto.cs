namespace SellerProductAPI.Models.DTOs.Products;

public class ProductBrandDto
{
    public int Id { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
