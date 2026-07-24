namespace SellerProductAPI.Models.DTOs.Sellers;

public class SellerListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? MobileNo { get; set; }
    public string? Country { get; set; }
    public string? State { get; set; }
    public List<string> Skills { get; set; } = new();
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
