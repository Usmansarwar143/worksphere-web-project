using Microsoft.EntityFrameworkCore;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Interfaces;
using ResumeScreening.Infrastructure.Data;

namespace ResumeScreening.Infrastructure.Repositories;

public class ResumeRepository : IResumeRepository
{
    private readonly AppDbContext _context;

    public ResumeRepository(AppDbContext context) => _context = context;

    public async Task<Resume?> GetByIdAsync(Guid id) =>
        await _context.Resumes
            .Include(r => r.ResumeSkills)
                .ThenInclude(rs => rs.Skill)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<Resume?> GetByUserIdAsync(Guid userId) =>
        await _context.Resumes
            .Include(r => r.ResumeSkills)
                .ThenInclude(rs => rs.Skill)
            .FirstOrDefaultAsync(r => r.UserId == userId);

    public async Task<Resume> AddAsync(Resume resume)
    {
        await _context.Resumes.AddAsync(resume);
        return resume;
    }

    public Task UpdateAsync(Resume resume)
    {
        _context.Resumes.Update(resume);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var resume = await _context.Resumes.FindAsync(id);
        if (resume != null)
            _context.Resumes.Remove(resume);
    }
}
