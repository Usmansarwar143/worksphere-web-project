using ResumeScreening.Application.DTOs;

namespace ResumeScreening.Application.Services.Interfaces;

public interface IApplicationService
{
    Task<ApplicationResponseDto> ApplyAsync(Guid candidateId, ApplyDto dto);
    Task<IEnumerable<ApplicationResponseDto>> GetCandidateApplicationsAsync(Guid candidateId);
    Task<IEnumerable<CandidateRankingDto>> GetRankedCandidatesAsync(Guid jobId, Guid recruiterId);
    Task<ApplicationResponseDto> UpdateStatusAsync(Guid applicationId, Guid recruiterId, UpdateApplicationStatusDto dto);
    Task<IEnumerable<CandidateRankingDto>> FilterCandidatesAsync(
        Guid jobId, Guid recruiterId, decimal? minScore, string? skill, string? experienceLevel);
}
