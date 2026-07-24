using System.ComponentModel.DataAnnotations;

namespace SellerProductAPI.Models.Entities;

public class Skill
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<UserSkill> UserSkills { get; set; } = new List<UserSkill>();
}
