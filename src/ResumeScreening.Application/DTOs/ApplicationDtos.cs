using System.ComponentModel.DataAnnotations;

namespace ResumeScreening.Application.DTOs;

public class ApplyDto
{
    [Required]
    public Guid JobId { get; set; }
}

public class ApplicationResponseDto
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public decimal MatchScore { get; set; }
    public List<string> MatchedSkills { get; set; } = new();
    public List<string> MissingSkills { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
}

public class CandidateRankingDto
{
    public Guid CandidateId { get; set; }
    public Guid ApplicationId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string CandidateEmail { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty;
    public decimal MatchScore { get; set; }
    public List<string> MatchedSkills { get; set; } = new();
    public List<string> MissingSkills { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
}

public class UpdateApplicationStatusDto
{
    [Required]
    public string Status { get; set; } = string.Empty; // Pending, Reviewed, Shortlisted, Rejected
}

public class MatchResultDto
{
    public decimal Score { get; set; }
    public List<string> MatchedSkills { get; set; } = new();
    public List<string> MissingSkills { get; set; } = new();
    public string ExperienceAssessment { get; set; } = string.Empty;
}
