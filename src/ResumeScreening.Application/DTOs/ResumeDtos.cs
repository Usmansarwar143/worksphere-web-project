namespace ResumeScreening.Application.DTOs;

public class ResumeResponseDto
{
    public Guid Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public List<SkillDto> ExtractedSkills { get; set; } = new();
    public int TotalSkillsFound { get; set; }
}

public class SkillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}

public class SkillCategoryDto
{
    public string Category { get; set; } = string.Empty;
    public List<SkillDto> Skills { get; set; } = new();
}
