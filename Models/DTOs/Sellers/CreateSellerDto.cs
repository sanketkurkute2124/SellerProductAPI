using System.ComponentModel.DataAnnotations;

namespace SellerProductAPI.Models.DTOs.Sellers;

public class CreateSellerDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, Phone, MaxLength(20)]
    public string MobileNo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string State { get; set; } = string.Empty;

    [Required, MinLength(1, ErrorMessage = "At least one skill must be selected.")]
    public List<int> SkillIds { get; set; } = new();

    [Required, MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; } = string.Empty;
}
