using ResumeScreening.Application.DTOs;

namespace ResumeScreening.Application.Services.Interfaces;

public interface IJobService
{
    Task<JobResponseDto> CreateJobAsync(Guid recruiterId, JobCreateDto dto);
    Task<JobResponseDto?> GetJobByIdAsync(Guid jobId);
    Task<IEnumerable<JobListItemDto>> GetAllJobsAsync(Guid? candidateId = null);
    Task<IEnumerable<JobListItemDto>> GetRecruiterJobsAsync(Guid recruiterId);
    Task<JobResponseDto> UpdateJobAsync(Guid jobId, Guid recruiterId, JobUpdateDto dto);
    Task DeleteJobAsync(Guid jobId, Guid recruiterId);
    Task<IEnumerable<JobListItemDto>> SearchJobsAsync(string? keyword, string? experienceLevel, string? location);
}
