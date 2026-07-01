using System.ComponentModel.DataAnnotations;

namespace ResumeScreening.Application.DTOs;

public class JobCreateDto
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(5000, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string ExperienceLevel { get; set; } = "Mid";

    [StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public List<JobSkillDto> RequiredSkills { get; set; } = new();
}

public class JobUpdateDto
{
    [StringLength(200, MinimumLength = 3)]
    public string? Title { get; set; }

    [StringLength(5000, MinimumLength = 10)]
    public string? Description { get; set; }

    public string? ExperienceLevel { get; set; }
    public string? Location { get; set; }
    public bool? IsActive { get; set; }
    public List<JobSkillDto>? RequiredSkills { get; set; }
}

public class JobSkillDto
{
    [Required]
    public int SkillId { get; set; }

    [Range(1, 5)]
    public int Weight { get; set; } = 1;

    public bool IsRequired { get; set; } = true;
}

public class JobResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public RecruiterInfoDto Recruiter { get; set; } = null!;
    public List<JobSkillDetailDto> RequiredSkills { get; set; } = new();
    public int ApplicantCount { get; set; }
}

public class RecruiterInfoDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class JobSkillDetailDto
{
    public int SkillId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Weight { get; set; }
    public bool IsRequired { get; set; }
}

public class JobListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string RecruiterName { get; set; } = string.Empty;
    public int RequiredSkillCount { get; set; }
    public int ApplicantCount { get; set; }
    public decimal? MatchScore { get; set; } // Only for candidates
}
