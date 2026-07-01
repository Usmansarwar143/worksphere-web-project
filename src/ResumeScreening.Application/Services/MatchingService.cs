using Microsoft.Extensions.Logging;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Enums;
using ResumeScreening.Domain.Interfaces;

namespace ResumeScreening.Application.Services;

/// <summary>
/// Core matching algorithm implementation.
/// Calculates weighted skill matching scores between candidate resumes and job postings.
/// </summary>
public class MatchingService : IMatchingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<MatchingService> _logger;

    public MatchingService(IUnitOfWork unitOfWork, ILogger<MatchingService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Calculate match score between a resume and a job posting.
    /// 
    /// Algorithm:
    /// 1. Skill Matching: Compare candidate skills against job requirements
    /// 2. Weighted Score: Higher weight skills contribute more to the score
    /// 3. Experience Bonus: Matching experience level adds up to 20% bonus
    /// 4. Final Score = (SkillScore * 0.80) + (ExperienceBonus * 20), capped at 100
    /// </summary>
    public async Task<MatchResultDto> CalculateMatchAsync(Guid resumeId, Guid jobId)
    {
        var resume = await _unitOfWork.Resumes.GetByIdAsync(resumeId)
            ?? throw new KeyNotFoundException("Resume not found.");

        var job = await _unitOfWork.Jobs.GetByIdAsync(jobId)
            ?? throw new KeyNotFoundException("Job not found.");

        var candidate = await _unitOfWork.Users.GetByIdAsync(resume.UserId)
            ?? throw new KeyNotFoundException("Candidate not found.");

        // Get candidate's skills from resume
        var candidateSkillNames = resume.ResumeSkills
            .Select(rs => rs.Skill?.Name ?? "")
            .Where(n => !string.IsNullOrEmpty(n))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        // If resume skills weren't loaded with navigation, load them
        if (!candidateSkillNames.Any())
        {
            var allSkills = await _unitOfWork.Skills.GetAllAsync();
            var skillLookup = allSkills.ToDictionary(s => s.Id, s => s.Name);
            candidateSkillNames = resume.ResumeSkills
                .Where(rs => skillLookup.ContainsKey(rs.SkillId))
                .Select(rs => skillLookup[rs.SkillId])
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        // Get job's required skills with weights
        var jobSkills = job.JobSkills.Select(js => (
            SkillName: js.Skill?.Name ?? "",
            Weight: js.Weight,
            IsRequired: js.IsRequired
        )).Where(js => !string.IsNullOrEmpty(js.SkillName)).ToList();

        // If job skills weren't loaded with navigation, load them
        if (!jobSkills.Any())
        {
            var allSkills = await _unitOfWork.Skills.GetAllAsync();
            var skillLookup = allSkills.ToDictionary(s => s.Id, s => s.Name);
            jobSkills = job.JobSkills
                .Where(js => skillLookup.ContainsKey(js.SkillId))
                .Select(js => (
                    SkillName: skillLookup[js.SkillId],
                    Weight: js.Weight,
                    IsRequired: js.IsRequired
                )).ToList();
        }

        if (!jobSkills.Any())
        {
            return new MatchResultDto
            {
                Score = 0,
                MatchedSkills = new List<string>(),
                MissingSkills = new List<string>(),
                ExperienceAssessment = "No skills required for this job."
            };
        }

        // Step 1: Identify matched and missing skills
        var matchedSkills = new List<string>();
        var missingSkills = new List<string>();

        foreach (var jobSkill in jobSkills)
        {
            if (candidateSkillNames.Contains(jobSkill.SkillName))
                matchedSkills.Add(jobSkill.SkillName);
            else
                missingSkills.Add(jobSkill.SkillName);
        }

        // Step 2: Calculate weighted skill score
        var skillScore = CalculateWeightedSkillScore(candidateSkillNames, jobSkills);

        // Step 3: Calculate experience bonus
        var experienceBonus = CalculateExperienceBonus(candidate.ExperienceLevel, job.ExperienceLevel);

        // Step 4: Final score calculation
        // 80% from skills, 20% from experience
        var finalScore = Math.Round((skillScore * 0.80m) + (experienceBonus * 20m), 2);
        finalScore = Math.Min(finalScore, 100m);
        finalScore = Math.Max(finalScore, 0m);

        var experienceAssessment = GetExperienceAssessment(candidate.ExperienceLevel, job.ExperienceLevel);

        _logger.LogInformation(
            "Match calculated: Resume={ResumeId}, Job={JobId}, Score={Score}, Matched={Matched}, Missing={Missing}",
            resumeId, jobId, finalScore, matchedSkills.Count, missingSkills.Count);

        return new MatchResultDto
        {
            Score = finalScore,
            MatchedSkills = matchedSkills,
            MissingSkills = missingSkills,
            ExperienceAssessment = experienceAssessment
        };
    }

    /// <summary>
    /// Calculate weighted skill score.
    /// Each skill has a weight (1-5). Higher weight = more important.
    /// Score = (Sum of matched skill weights / Total weight) * 100
    /// </summary>
    public decimal CalculateWeightedSkillScore(
        IEnumerable<string> candidateSkills,
        IEnumerable<(string SkillName, int Weight, bool IsRequired)> jobSkills)
    {
        var candidateSkillSet = new HashSet<string>(candidateSkills, StringComparer.OrdinalIgnoreCase);
        var jobSkillList = jobSkills.ToList();

        if (!jobSkillList.Any()) return 0;

        decimal totalWeight = jobSkillList.Sum(s => s.Weight);
        decimal matchedWeight = jobSkillList
            .Where(s => candidateSkillSet.Contains(s.SkillName))
            .Sum(s => s.Weight);

        if (totalWeight == 0) return 0;

        return Math.Round((matchedWeight / totalWeight) * 100m, 2);
    }

    /// <summary>
    /// Calculate experience level bonus.
    /// Returns 1.0 if candidate meets or exceeds requirement.
    /// Returns 0.5 if within one level below.
    /// Returns 0.0 otherwise.
    /// </summary>
    private decimal CalculateExperienceBonus(ExperienceLevel candidateLevel, ExperienceLevel requiredLevel)
    {
        var diff = (int)candidateLevel - (int)requiredLevel;

        if (diff >= 0) return 1.0m;   // Meets or exceeds
        if (diff == -1) return 0.5m;   // One level below
        return 0.0m;                    // More than one level below
    }

    private string GetExperienceAssessment(ExperienceLevel candidateLevel, ExperienceLevel requiredLevel)
    {
        var diff = (int)candidateLevel - (int)requiredLevel;

        if (diff > 0) return $"Exceeds requirement ({candidateLevel} vs {requiredLevel} required) — Strong match";
        if (diff == 0) return $"Meets requirement ({candidateLevel}) — Good match";
        if (diff == -1) return $"Slightly below requirement ({candidateLevel} vs {requiredLevel} required) — Acceptable";
        return $"Below requirement ({candidateLevel} vs {requiredLevel} required) — Gap identified";
    }
}
