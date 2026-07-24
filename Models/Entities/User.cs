using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SellerProductAPI.Models.Entities;

/// <summary>
/// Represents both Admin and Seller accounts, differentiated by Role.
/// </summary>
public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    // Seller-specific fields (nullable for Admin accounts)
    [MaxLength(20)]
    public string? MobileNo { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();

    [NotMapped]
    public IEnumerable<string> SkillNames => UserSkills.Select(us => us.Skill?.Name ?? string.Empty);

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
