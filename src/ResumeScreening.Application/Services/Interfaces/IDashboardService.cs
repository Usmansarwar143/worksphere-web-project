using ResumeScreening.Application.DTOs;

namespace ResumeScreening.Application.Services.Interfaces;

public interface IDashboardService
{
    Task<RecruiterDashboardDto> GetRecruiterDashboardAsync(Guid recruiterId);
    Task<CandidateDashboardDto> GetCandidateDashboardAsync(Guid candidateId);
}
