using ResumeScreening.Domain.Entities;

namespace ResumeScreening.Domain.Interfaces;

public interface IResumeRepository
{
    Task<Resume?> GetByIdAsync(Guid id);
    Task<Resume?> GetByUserIdAsync(Guid userId);
    Task<Resume> AddAsync(Resume resume);
    Task UpdateAsync(Resume resume);
    Task DeleteAsync(Guid id);
}
