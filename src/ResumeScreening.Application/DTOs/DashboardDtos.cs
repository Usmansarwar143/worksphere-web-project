namespace ResumeScreening.Application.DTOs;

public class RecruiterDashboardDto
{
    public int TotalJobsPosted { get; set; }
    public int ActiveJobs { get; set; }
    public int TotalApplicants { get; set; }
    public int ShortlistedCandidates { get; set; }
    public List<TopCandidateDto> TopCandidates { get; set; } = new();
    public List<JobAnalyticsDto> RecentJobs { get; set; } = new();
    public List<SkillDemandDto> TopSkillsDemand { get; set; } = new();
}

public class CandidateDashboardDto
{
    public int TotalApplications { get; set; }
    public int PendingApplications { get; set; }
    public int ShortlistedCount { get; set; }
    public decimal AverageMatchScore { get; set; }
    public decimal HighestMatchScore { get; set; }
    public List<ApplicationResponseDto> RecentApplications { get; set; } = new();
    public List<JobListItemDto> RecommendedJobs { get; set; } = new();
    public List<string> TopSkills { get; set; } = new();
}

public class TopCandidateDto
{
    public Guid CandidateId { get; set; }
    public string CandidateName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public decimal MatchScore { get; set; }
}

public class JobAnalyticsDto
{
    public Guid JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public int ApplicantCount { get; set; }
    public decimal AverageScore { get; set; }
    public decimal HighestScore { get; set; }
    public bool IsActive { get; set; }
}

public class SkillDemandDto
{
    public string SkillName { get; set; } = string.Empty;
    public int DemandCount { get; set; }
}
