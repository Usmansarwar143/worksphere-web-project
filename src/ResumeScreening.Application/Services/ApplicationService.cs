using System.Text.Json;
using Microsoft.Extensions.Logging;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;
using ResumeScreening.Domain.Enums;
using ResumeScreening.Domain.Interfaces;

namespace ResumeScreening.Application.Services;

public class ApplicationService : IApplicationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMatchingService _matchingService;
    private readonly ILogger<ApplicationService> _logger;

    public ApplicationService(
        IUnitOfWork unitOfWork,
        IMatchingService matchingService,
        ILogger<ApplicationService> logger)
    {
        _unitOfWork = unitOfWork;
        _matchingService = matchingService;
        _logger = logger;
    }

    public async Task<ApplicationResponseDto> ApplyAsync(Guid candidateId, ApplyDto dto)
    {
        // Verify the job exists and is active
        var job = await _unitOfWork.Jobs.GetByIdAsync(dto.JobId)
            ?? throw new KeyNotFoundException("Job not found.");

        if (!job.IsActive)
            throw new InvalidOperationException("This job is no longer accepting applications.");

        // Check if already applied
        if (await _unitOfWork.Applications.HasAppliedAsync(candidateId, dto.JobId))
            throw new InvalidOperationException("You have already applied to this job.");

        // Get candidate's resume
        var resume = await _unitOfWork.Resumes.GetByUserIdAsync(candidateId)
            ?? throw new InvalidOperationException("Please upload your resume before applying.");

        // Calculate match score
        var matchResult = await _matchingService.CalculateMatchAsync(resume.Id, dto.JobId);

        var application = new Domain.Entities.Application
        {
            CandidateId = candidateId,
            JobId = dto.JobId,
            ResumeId = resume.Id,
            MatchScore = matchResult.Score,
            MatchedSkillsJson = JsonSerializer.Serialize(matchResult.MatchedSkills),
            MissingSkillsJson = JsonSerializer.Serialize(matchResult.MissingSkills)
        };

        await _unitOfWork.Applications.AddAsync(application);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Application submitted: Candidate={CandidateId}, Job={JobId}, Score={Score}",
            candidateId, dto.JobId, matchResult.Score);

        return new ApplicationResponseDto
        {
            Id = application.Id,
            JobId = dto.JobId,
            JobTitle = job.Title,
            MatchScore = matchResult.Score,
            MatchedSkills = matchResult.MatchedSkills,
            MissingSkills = matchResult.MissingSkills,
            Status = application.Status.ToString(),
            AppliedAt = application.AppliedAt
        };
    }

    public async Task<IEnumerable<ApplicationResponseDto>> GetCandidateApplicationsAsync(Guid candidateId)
    {
        var applications = await _unitOfWork.Applications.GetByCandidateIdAsync(candidateId);
        var result = new List<ApplicationResponseDto>();

        foreach (var app in applications)
        {
            var job = app.Job ?? await _unitOfWork.Jobs.GetByIdAsync(app.JobId);
            result.Add(new ApplicationResponseDto
            {
                Id = app.Id,
                JobId = app.JobId,
                JobTitle = job?.Title ?? "Unknown Job",
                MatchScore = app.MatchScore,
                MatchedSkills = DeserializeSkills(app.MatchedSkillsJson),
                MissingSkills = DeserializeSkills(app.MissingSkillsJson),
                Status = app.Status.ToString(),
                AppliedAt = app.AppliedAt
            });
        }

        return result.OrderByDescending(a => a.AppliedAt);
    }

    public async Task<IEnumerable<CandidateRankingDto>> GetRankedCandidatesAsync(Guid jobId, Guid recruiterId)
    {
        // Verify the job belongs to this recruiter
        var job = await _unitOfWork.Jobs.GetByIdAsync(jobId)
            ?? throw new KeyNotFoundException("Job not found.");

        if (job.RecruiterId != recruiterId)
            throw new UnauthorizedAccessException("You can only view candidates for your own job postings.");

        var applications = await _unitOfWork.Applications.GetRankedCandidatesAsync(jobId);
        var result = new List<CandidateRankingDto>();

        foreach (var app in applications)
        {
            var candidate = app.Candidate ?? await _unitOfWork.Users.GetByIdAsync(app.CandidateId);
            result.Add(new CandidateRankingDto
            {
                CandidateId = app.CandidateId,
                ApplicationId = app.Id,
                CandidateName = candidate?.FullName ?? "Unknown",
                CandidateEmail = candidate?.Email ?? "",
                ExperienceLevel = candidate?.ExperienceLevel.ToString() ?? "",
                MatchScore = app.MatchScore,
                MatchedSkills = DeserializeSkills(app.MatchedSkillsJson),
                MissingSkills = DeserializeSkills(app.MissingSkillsJson),
                Status = app.Status.ToString(),
                AppliedAt = app.AppliedAt
            });
        }

        return result; // Already ordered by score descending from repository
    }

    public async Task<ApplicationResponseDto> UpdateStatusAsync(Guid applicationId, Guid recruiterId, UpdateApplicationStatusDto dto)
    {
        var application = await _unitOfWork.Applications.GetByIdAsync(applicationId)
            ?? throw new KeyNotFoundException("Application not found.");

        var job = await _unitOfWork.Jobs.GetByIdAsync(application.JobId)
            ?? throw new KeyNotFoundException("Job not found.");

        if (job.RecruiterId != recruiterId)
            throw new UnauthorizedAccessException("You can only manage applications for your own job postings.");

        if (!Enum.TryParse<ApplicationStatus>(dto.Status, true, out var status))
            throw new ArgumentException("Invalid status. Must be: Pending, Reviewed, Shortlisted, or Rejected.");

        application.Status = status;
        await _unitOfWork.Applications.UpdateAsync(application);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Application {AppId} status updated to {Status}", applicationId, status);

        return new ApplicationResponseDto
        {
            Id = application.Id,
            JobId = application.JobId,
            JobTitle = job.Title,
            MatchScore = application.MatchScore,
            MatchedSkills = DeserializeSkills(application.MatchedSkillsJson),
            MissingSkills = DeserializeSkills(application.MissingSkillsJson),
            Status = application.Status.ToString(),
            AppliedAt = application.AppliedAt
        };
    }

    public async Task<IEnumerable<CandidateRankingDto>> FilterCandidatesAsync(
        Guid jobId, Guid recruiterId, decimal? minScore, string? skill, string? experienceLevel)
    {
        var ranked = await GetRankedCandidatesAsync(jobId, recruiterId);
        var filtered = ranked.AsEnumerable();

        if (minScore.HasValue)
            filtered = filtered.Where(c => c.MatchScore >= minScore.Value);

        if (!string.IsNullOrWhiteSpace(skill))
            filtered = filtered.Where(c => c.MatchedSkills.Any(s =>
                s.Contains(skill, StringComparison.OrdinalIgnoreCase)));

        if (!string.IsNullOrWhiteSpace(experienceLevel))
            filtered = filtered.Where(c =>
                c.ExperienceLevel.Equals(experienceLevel, StringComparison.OrdinalIgnoreCase));

        return filtered.ToList();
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
