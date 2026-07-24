namespace SellerProductAPI.Models.Entities;

/// <summary>
/// Join entity for the many-to-many relationship between Seller (User) and Skill.
/// </summary>
public class UserSkill
{
    public int UserId { get; set; }
    public User? User { get; set; }

    public int SkillId { get; set; }
    public Skill? Skill { get; set; }
}
