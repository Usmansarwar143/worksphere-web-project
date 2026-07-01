using ResumeScreening.Domain.Entities;

namespace ResumeScreening.Domain.Interfaces;

public interface ISkillRepository
{
    Task<Skill?> GetByIdAsync(int id);
    Task<Skill?> GetByNameAsync(string name);
    Task<IEnumerable<Skill>> GetAllAsync();
    Task<IEnumerable<Skill>> GetByCategoryAsync(string category);
    Task<IEnumerable<string>> GetCategoriesAsync();
    Task<IEnumerable<Skill>> GetByIdsAsync(IEnumerable<int> ids);
    Task<Skill> AddAsync(Skill skill);
    Task AddRangeAsync(IEnumerable<Skill> skills);
}
