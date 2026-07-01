using ResumeScreening.Domain.Enums;

namespace ResumeScreening.Domain.Entities;

public class Application
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CandidateId { get; set; }
    public Guid JobId { get; set; }
    public Guid ResumeId { get; set; }
    public decimal MatchScore { get; set; }
    public string MatchedSkillsJson { get; set; } = "[]";
    public string MissingSkillsJson { get; set; } = "[]";
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User Candidate { get; set; } = null!;
    public Job Job { get; set; } = null!;
    public Resume Resume { get; set; } = null!;
}
