using System.ComponentModel.DataAnnotations;

namespace SellerProductAPI.Models.DTOs.Auth;

public class SellerLoginDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
