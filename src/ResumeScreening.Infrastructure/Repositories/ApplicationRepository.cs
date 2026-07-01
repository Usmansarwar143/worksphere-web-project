using Microsoft.EntityFrameworkCore;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Enums;
using ResumeScreening.Domain.Interfaces;
using ResumeScreening.Infrastructure.Data;

namespace ResumeScreening.Infrastructure.Repositories;

public class ApplicationRepository : IApplicationRepository
{
    private readonly AppDbContext _context;

    public ApplicationRepository(AppDbContext context) => _context = context;

    public async Task<Domain.Entities.Application?> GetByIdAsync(Guid id) =>
        await _context.Applications
            .Include(a => a.Candidate)
            .Include(a => a.Job)
            .Include(a => a.Resume)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<IEnumerable<Domain.Entities.Application>> GetByJobIdAsync(Guid jobId) =>
        await _context.Applications
            .Include(a => a.Candidate)
            .Include(a => a.Resume)
            .Where(a => a.JobId == jobId)
            .OrderByDescending(a => a.MatchScore)
            .ToListAsync();

    public async Task<IEnumerable<Domain.Entities.Application>> GetByCandidateIdAsync(Guid candidateId) =>
        await _context.Applications
            .Include(a => a.Job)
            .Where(a => a.CandidateId == candidateId)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

    public async Task<Domain.Entities.Application> AddAsync(Domain.Entities.Application application)
    {
        await _context.Applications.AddAsync(application);
        return application;
    }

    public Task UpdateAsync(Domain.Entities.Application application)
    {
        _context.Applications.Update(application);
        return Task.CompletedTask;
    }

    public async Task<bool> HasAppliedAsync(Guid candidateId, Guid jobId) =>
        await _context.Applications.AnyAsync(a => a.CandidateId == candidateId && a.JobId == jobId);

    public async Task<IEnumerable<Domain.Entities.Application>> GetRankedCandidatesAsync(Guid jobId) =>
        await _context.Applications
            .Include(a => a.Candidate)
            .Include(a => a.Resume)
                .ThenInclude(r => r.ResumeSkills)
                    .ThenInclude(rs => rs.Skill)
            .Where(a => a.JobId == jobId)
            .OrderByDescending(a => a.MatchScore)
            .ToListAsync();

    public async Task<int> GetApplicationCountByJobAsync(Guid jobId) =>
        await _context.Applications.CountAsync(a => a.JobId == jobId);

    public async Task<int> GetApplicationCountByCandidateAsync(Guid candidateId) =>
        await _context.Applications.CountAsync(a => a.CandidateId == candidateId);
}
