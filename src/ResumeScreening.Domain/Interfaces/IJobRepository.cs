using ResumeScreening.Domain.Entities;

namespace ResumeScreening.Domain.Interfaces;

public interface IJobRepository
{
    Task<Job?> GetByIdAsync(Guid id);
    Task<IEnumerable<Job>> GetAllAsync(bool activeOnly = true);
    Task<IEnumerable<Job>> GetByRecruiterIdAsync(Guid recruiterId);
    Task<Job> AddAsync(Job job);
    Task UpdateAsync(Job job);
    Task DeleteAsync(Guid id);
    Task<int> GetApplicantCountAsync(Guid jobId);
}
