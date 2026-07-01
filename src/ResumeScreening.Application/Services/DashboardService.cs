using System.Text.Json;
using Microsoft.Extensions.Logging;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;
using ResumeScreening.Domain.Enums;
using ResumeScreening.Domain.Interfaces;

namespace ResumeScreening.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(IUnitOfWork unitOfWork, ILogger<DashboardService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<RecruiterDashboardDto> GetRecruiterDashboardAsync(Guid recruiterId)
    {
        var jobs = await _unitOfWork.Jobs.GetByRecruiterIdAsync(recruiterId);
        var jobList = jobs.ToList();

        var totalApplicants = 0;
        var shortlisted = 0;
        var topCandidates = new List<TopCandidateDto>();
        var jobAnalytics = new List<JobAnalyticsDto>();
        var skillDemand = new Dictionary<string, int>();

        foreach (var job in jobList)
        {
            var applications = await _unitOfWork.Applications.GetByJobIdAsync(job.Id);
            var appList = applications.ToList();

            totalApplicants += appList.Count;
            shortlisted += appList.Count(a => a.Status == ApplicationStatus.Shortlisted);

            // Job analytics
            jobAnalytics.Add(new JobAnalyticsDto
            {
                JobId = job.Id,
                JobTitle = job.Title,
                ApplicantCount = appList.Count,
                AverageScore = appList.Any() ? Math.Round(appList.Average(a => a.MatchScore), 1) : 0,
                HighestScore = appList.Any() ? appList.Max(a => a.MatchScore) : 0,
                IsActive = job.IsActive
            });

            // Top candidates from this job
            foreach (var app in appList.OrderByDescending(a => a.MatchScore).Take(3))
            {
                var candidate = app.Candidate ?? await _unitOfWork.Users.GetByIdAsync(app.CandidateId);
                topCandidates.Add(new TopCandidateDto
                {
                    CandidateId = app.CandidateId,
                    CandidateName = candidate?.FullName ?? "Unknown",
                    JobTitle = job.Title,
                    MatchScore = app.MatchScore
                });
            }

            // Skill demand tracking
            var allSkills = await _unitOfWork.Skills.GetAllAsync();
            var skillLookup = allSkills.ToDictionary(s => s.Id, s => s.Name);
            foreach (var js in job.JobSkills)
            {
                var name = skillLookup.GetValueOrDefault(js.SkillId, "Unknown");
                skillDemand[name] = skillDemand.GetValueOrDefault(name, 0) + 1;
            }
        }

        return new RecruiterDashboardDto
        {
            TotalJobsPosted = jobList.Count,
            ActiveJobs = jobList.Count(j => j.IsActive),
            TotalApplicants = totalApplicants,
            ShortlistedCandidates = shortlisted,
            TopCandidates = topCandidates
                .OrderByDescending(c => c.MatchScore)
                .Take(10)
                .ToList(),
            RecentJobs = jobAnalytics
                .OrderByDescending(j => j.ApplicantCount)
                .Take(5)
                .ToList(),
            TopSkillsDemand = skillDemand
                .OrderByDescending(kv => kv.Value)
                .Take(10)
                .Select(kv => new SkillDemandDto { SkillName = kv.Key, DemandCount = kv.Value })
                .ToList()
        };
    }

    public async Task<CandidateDashboardDto> GetCandidateDashboardAsync(Guid candidateId)
    {
        var applications = await _unitOfWork.Applications.GetByCandidateIdAsync(candidateId);
        var appList = applications.ToList();

        var resume = await _unitOfWork.Resumes.GetByUserIdAsync(candidateId);

        // Get candidate's skills
        var topSkills = new List<string>();
        if (resume != null)
        {
            var allSkills = await _unitOfWork.Skills.GetAllAsync();
            var skillLookup = allSkills.ToDictionary(s => s.Id, s => s.Name);
            topSkills = resume.ResumeSkills
                .Where(rs => skillLookup.ContainsKey(rs.SkillId))
                .Select(rs => skillLookup[rs.SkillId])
                .ToList();
        }

        var recentApplications = appList
            .OrderByDescending(a => a.AppliedAt)
            .Take(5)
            .Select(a =>
            {
                var job = a.Job;
                return new ApplicationResponseDto
                {
                    Id = a.Id,
                    JobId = a.JobId,
                    JobTitle = job?.Title ?? "Unknown",
                    MatchScore = a.MatchScore,
                    MatchedSkills = DeserializeSkills(a.MatchedSkillsJson),
                    MissingSkills = DeserializeSkills(a.MissingSkillsJson),
                    Status = a.Status.ToString(),
                    AppliedAt = a.AppliedAt
                };
            }).ToList();

        // Get recommended jobs (jobs not yet applied to)
        var appliedJobIds = appList.Select(a => a.JobId).ToHashSet();
        var allJobs = await _unitOfWork.Jobs.GetAllAsync(true);
        var recommendedJobs = allJobs
            .Where(j => !appliedJobIds.Contains(j.Id))
            .Take(5)
            .Select(j => new JobListItemDto
            {
                Id = j.Id,
                Title = j.Title,
                ExperienceLevel = j.ExperienceLevel.ToString(),
                Location = j.Location,
                IsActive = j.IsActive,
                CreatedAt = j.CreatedAt,
                RequiredSkillCount = j.JobSkills.Count
            }).ToList();

        return new CandidateDashboardDto
        {
            TotalApplications = appList.Count,
            PendingApplications = appList.Count(a => a.Status == ApplicationStatus.Pending),
            ShortlistedCount = appList.Count(a => a.Status == ApplicationStatus.Shortlisted),
            AverageMatchScore = appList.Any() ? Math.Round(appList.Average(a => a.MatchScore), 1) : 0,
            HighestMatchScore = appList.Any() ? appList.Max(a => a.MatchScore) : 0,
            RecentApplications = recentApplications,
            RecommendedJobs = recommendedJobs,
            TopSkills = topSkills
        };
    }

    private List<string> DeserializeSkills(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
}
