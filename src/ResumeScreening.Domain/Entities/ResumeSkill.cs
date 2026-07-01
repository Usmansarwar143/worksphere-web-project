namespace ResumeScreening.Domain.Entities;

public class ResumeSkill
{
    public Guid ResumeId { get; set; }
    public int SkillId { get; set; }

    // Navigation properties
    public Resume Resume { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
