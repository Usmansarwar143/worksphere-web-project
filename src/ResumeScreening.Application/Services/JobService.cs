using Microsoft.Extensions.Logging;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Enums;
using ResumeScreening.Domain.Interfaces;

namespace ResumeScreening.Application.Services;

public class JobService : IJobService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<JobService> _logger;

    public JobService(IUnitOfWork unitOfWork, ILogger<JobService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<JobResponseDto> CreateJobAsync(Guid recruiterId, JobCreateDto dto)
    {
        if (!Enum.TryParse<ExperienceLevel>(dto.ExperienceLevel, true, out var expLevel))
            throw new ArgumentException("Invalid experience level.");

        // Validate that all skill IDs exist
        var skillIds = dto.RequiredSkills.Select(s => s.SkillId).ToList();
        var existingSkills = await _unitOfWork.Skills.GetByIdsAsync(skillIds);
        var existingSkillIds = existingSkills.Select(s => s.Id).ToHashSet();

        var invalidSkillIds = skillIds.Where(id => !existingSkillIds.Contains(id)).ToList();
        if (invalidSkillIds.Any())
            throw new ArgumentException($"Invalid skill IDs: {string.Join(", ", invalidSkillIds)}");

        var job = new Job
        {
            RecruiterId = recruiterId,
            Title = dto.Title,
            Description = dto.Description,
            ExperienceLevel = expLevel,
            Location = dto.Location
        };

        foreach (var skillDto in dto.RequiredSkills)
        {
            job.JobSkills.Add(new JobSkill
            {
                JobId = job.Id,
                SkillId = skillDto.SkillId,
                Weight = Math.Clamp(skillDto.Weight, 1, 5),
                IsRequired = skillDto.IsRequired
            });
        }

        await _unitOfWork.Jobs.AddAsync(job);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Job created: {JobTitle} by recruiter {RecruiterId}", dto.Title, recruiterId);

        return await MapToResponseDto(job);
    }

    public async Task<JobResponseDto?> GetJobByIdAsync(Guid jobId)
    {
        var job = await _unitOfWork.Jobs.GetByIdAsync(jobId);
        if (job == null) return null;
        return await MapToResponseDto(job);
    }

    public async Task<IEnumerable<JobListItemDto>> GetAllJobsAsync(Guid? candidateId = null)
    {
        var jobs = await _unitOfWork.Jobs.GetAllAsync(true);
        var result = new List<JobListItemDto>();

        foreach (var job in jobs)
        {
            var item = await MapToListItem(job);

            // If a candidate is viewing, calculate their match score
            if (candidateId.HasValue)
            {
                var resume = await _unitOfWork.Resumes.GetByUserIdAsync(candidateId.Value);
                if (resume != null)
                {
                    var candidateSkills = resume.ResumeSkills
                        .Select(rs => rs.Skill?.Name ?? "")
                        .Where(n => !string.IsNullOrEmpty(n))
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    if (!candidateSkills.Any())
                    {
                        var allSkills = await _unitOfWork.Skills.GetAllAsync();
                        var lookup = allSkills.ToDictionary(s => s.Id, s => s.Name);
                        candidateSkills = resume.ResumeSkills
                            .Where(rs => lookup.ContainsKey(rs.SkillId))
                            .Select(rs => lookup[rs.SkillId])
                            .ToHashSet(StringComparer.OrdinalIgnoreCase);
                    }

                    var totalWeight = job.JobSkills.Sum(js => js.Weight);
                    if (totalWeight > 0)
                    {
                        var allSkillsList = await _unitOfWork.Skills.GetAllAsync();
                        var skillLookup = allSkillsList.ToDictionary(s => s.Id, s => s.Name);
                        var matchedWeight = job.JobSkills
                            .Where(js => skillLookup.ContainsKey(js.SkillId) && candidateSkills.Contains(skillLookup[js.SkillId]))
                            .Sum(js => js.Weight);
                        item.MatchScore = Math.Round((decimal)matchedWeight / totalWeight * 100, 1);
                    }
                }
            }

            result.Add(item);
        }

        return result;
    }

    public async Task<IEnumerable<JobListItemDto>> GetRecruiterJobsAsync(Guid recruiterId)
    {
        var jobs = await _unitOfWork.Jobs.GetByRecruiterIdAsync(recruiterId);
        var result = new List<JobListItemDto>();
        foreach (var job in jobs)
            result.Add(await MapToListItem(job));
        return result;
    }

    public async Task<JobResponseDto> UpdateJobAsync(Guid jobId, Guid recruiterId, JobUpdateDto dto)
    {
        var job = await _unitOfWork.Jobs.GetByIdAsync(jobId)
            ?? throw new KeyNotFoundException("Job not found.");

        if (job.RecruiterId != recruiterId)
            throw new UnauthorizedAccessException("You can only edit your own job postings.");

        if (!string.IsNullOrEmpty(dto.Title)) job.Title = dto.Title;
        if (!string.IsNullOrEmpty(dto.Description)) job.Description = dto.Description;
        if (!string.IsNullOrEmpty(dto.Location)) job.Location = dto.Location;
        if (dto.IsActive.HasValue) job.IsActive = dto.IsActive.Value;

        if (!string.IsNullOrEmpty(dto.ExperienceLevel))
        {
            if (Enum.TryParse<ExperienceLevel>(dto.ExperienceLevel, true, out var expLevel))
                job.ExperienceLevel = expLevel;
        }

        if (dto.RequiredSkills != null)
        {
            job.JobSkills.Clear();
            foreach (var skillDto in dto.RequiredSkills)
            {
                job.JobSkills.Add(new JobSkill
                {
                    JobId = job.Id,
                    SkillId = skillDto.SkillId,
                    Weight = Math.Clamp(skillDto.Weight, 1, 5),
                    IsRequired = skillDto.IsRequired
                });
            }
        }

        await _unitOfWork.Jobs.UpdateAsync(job);
        await _unitOfWork.SaveChangesAsync();

        return await MapToResponseDto(job);
    }

    public async Task DeleteJobAsync(Guid jobId, Guid recruiterId)
    {
        var job = await _unitOfWork.Jobs.GetByIdAsync(jobId)
            ?? throw new KeyNotFoundException("Job not found.");

        if (job.RecruiterId != recruiterId)
            throw new UnauthorizedAccessException("You can only delete your own job postings.");

        await _unitOfWork.Jobs.DeleteAsync(jobId);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<JobListItemDto>> SearchJobsAsync(string? keyword, string? experienceLevel, string? location)
    {
        var jobs = await _unitOfWork.Jobs.GetAllAsync(true);
        var filtered = jobs.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.ToLowerInvariant();
            filtered = filtered.Where(j =>
                j.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                j.Description.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(experienceLevel) && Enum.TryParse<ExperienceLevel>(experienceLevel, true, out var expLvl))
        {
            filtered = filtered.Where(j => j.ExperienceLevel == expLvl);
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            filtered = filtered.Where(j =>
                j.Location.Contains(location, StringComparison.OrdinalIgnoreCase));
        }

        var result = new List<JobListItemDto>();
        foreach (var job in filtered)
            result.Add(await MapToListItem(job));
        return result;
    }

    private async Task<JobResponseDto> MapToResponseDto(Job job)
    {
        var recruiter = job.Recruiter ?? await _unitOfWork.Users.GetByIdAsync(job.RecruiterId);
        var allSkills = await _unitOfWork.Skills.GetAllAsync();
        var skillLookup = allSkills.ToDictionary(s => s.Id);

        return new JobResponseDto
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            ExperienceLevel = job.ExperienceLevel.ToString(),
            Location = job.Location,
            IsActive = job.IsActive,
            CreatedAt = job.CreatedAt,
            Recruiter = new RecruiterInfoDto
            {
                Id = recruiter?.Id ?? Guid.Empty,
                FullName = recruiter?.FullName ?? "",
                Email = recruiter?.Email ?? ""
            },
            RequiredSkills = job.JobSkills.Select(js =>
            {
                var skill = skillLookup.GetValueOrDefault(js.SkillId);
                return new JobSkillDetailDto
                {
                    SkillId = js.SkillId,
                    SkillName = skill?.Name ?? "Unknown",
                    Category = skill?.Category ?? "",
                    Weight = js.Weight,
                    IsRequired = js.IsRequired
                };
            }).ToList(),
            ApplicantCount = await _unitOfWork.Jobs.GetApplicantCountAsync(job.Id)
        };
    }

    private async Task<JobListItemDto> MapToListItem(Job job)
    {
        var recruiter = job.Recruiter ?? await _unitOfWork.Users.GetByIdAsync(job.RecruiterId);
        return new JobListItemDto
        {
            Id = job.Id,
            Title = job.Title,
            ExperienceLevel = job.ExperienceLevel.ToString(),
            Location = job.Location,
            IsActive = job.IsActive,
            CreatedAt = job.CreatedAt,
            RecruiterName = recruiter?.FullName ?? "",
            RequiredSkillCount = job.JobSkills.Count,
            ApplicantCount = await _unitOfWork.Jobs.GetApplicantCountAsync(job.Id)
        };
    }
}
