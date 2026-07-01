namespace ResumeScreening.Domain.Entities;

public class JobSkill
{
    public Guid JobId { get; set; }
    public int SkillId { get; set; }
    public int Weight { get; set; } = 1; // 1-5 importance scale
    public bool IsRequired { get; set; } = true;

    // Navigation properties
    public Job Job { get; set; } = null!;
    public Skill Skill { get; set; } = null!;
}
