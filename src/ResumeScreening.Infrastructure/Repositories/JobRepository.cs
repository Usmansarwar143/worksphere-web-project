using Microsoft.EntityFrameworkCore;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Interfaces;
using ResumeScreening.Infrastructure.Data;

namespace ResumeScreening.Infrastructure.Repositories;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _context;

    public JobRepository(AppDbContext context) => _context = context;

    public async Task<Job?> GetByIdAsync(Guid id) =>
        await _context.Jobs
            .Include(j => j.Recruiter)
            .Include(j => j.JobSkills)
                .ThenInclude(js => js.Skill)
            .FirstOrDefaultAsync(j => j.Id == id);

    public async Task<IEnumerable<Job>> GetAllAsync(bool activeOnly = true)
    {
        var query = _context.Jobs
            .Include(j => j.Recruiter)
            .Include(j => j.JobSkills)
                .ThenInclude(js => js.Skill)
            .AsQueryable();

        if (activeOnly)
            query = query.Where(j => j.IsActive);

        return await query.OrderByDescending(j => j.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<Job>> GetByRecruiterIdAsync(Guid recruiterId) =>
        await _context.Jobs
            .Include(j => j.JobSkills)
                .ThenInclude(js => js.Skill)
            .Where(j => j.RecruiterId == recruiterId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

    public async Task<Job> AddAsync(Job job)
    {
        await _context.Jobs.AddAsync(job);
        return job;
    }

    public Task UpdateAsync(Job job)
    {
        _context.Jobs.Update(job);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job != null)
            _context.Jobs.Remove(job);
    }

    public async Task<int> GetApplicantCountAsync(Guid jobId) =>
        await _context.Applications.CountAsync(a => a.JobId == jobId);
}
