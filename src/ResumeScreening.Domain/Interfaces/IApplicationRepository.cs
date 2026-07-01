using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Enums;

namespace ResumeScreening.Domain.Interfaces;

public interface IApplicationRepository
{
    Task<Application?> GetByIdAsync(Guid id);
    Task<IEnumerable<Application>> GetByJobIdAsync(Guid jobId);
    Task<IEnumerable<Application>> GetByCandidateIdAsync(Guid candidateId);
    Task<Application> AddAsync(Application application);
    Task UpdateAsync(Application application);
    Task<bool> HasAppliedAsync(Guid candidateId, Guid jobId);
    Task<IEnumerable<Application>> GetRankedCandidatesAsync(Guid jobId);
    Task<int> GetApplicationCountByJobAsync(Guid jobId);
    Task<int> GetApplicationCountByCandidateAsync(Guid candidateId);
}
