using Microsoft.EntityFrameworkCore;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Interfaces;
using ResumeScreening.Infrastructure.Data;

namespace ResumeScreening.Infrastructure.Repositories;

public class SkillRepository : ISkillRepository
{
    private readonly AppDbContext _context;

    public SkillRepository(AppDbContext context) => _context = context;

    public async Task<Skill?> GetByIdAsync(int id) =>
        await _context.Skills.FindAsync(id);

    public async Task<Skill?> GetByNameAsync(string name) =>
        await _context.Skills.FirstOrDefaultAsync(s => s.Name == name);

    public async Task<IEnumerable<Skill>> GetAllAsync() =>
        await _context.Skills.OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();

    public async Task<IEnumerable<Skill>> GetByCategoryAsync(string category) =>
        await _context.Skills.Where(s => s.Category == category).OrderBy(s => s.Name).ToListAsync();

    public async Task<IEnumerable<string>> GetCategoriesAsync() =>
        await _context.Skills.Select(s => s.Category).Distinct().OrderBy(c => c).ToListAsync();

    public async Task<IEnumerable<Skill>> GetByIdsAsync(IEnumerable<int> ids) =>
        await _context.Skills.Where(s => ids.Contains(s.Id)).ToListAsync();

    public async Task<Skill> AddAsync(Skill skill)
    {
        await _context.Skills.AddAsync(skill);
        return skill;
    }

    public async Task AddRangeAsync(IEnumerable<Skill> skills) =>
        await _context.Skills.AddRangeAsync(skills);
}
