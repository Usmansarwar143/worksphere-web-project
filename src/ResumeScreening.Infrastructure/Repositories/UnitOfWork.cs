using ResumeScreening.Domain.Interfaces;
using ResumeScreening.Infrastructure.Data;

namespace ResumeScreening.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IUserRepository Users { get; }
    public IResumeRepository Resumes { get; }
    public ISkillRepository Skills { get; }
    public IJobRepository Jobs { get; }
    public IApplicationRepository Applications { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new UserRepository(context);
        Resumes = new ResumeRepository(context);
        Skills = new SkillRepository(context);
        Jobs = new JobRepository(context);
        Applications = new ApplicationRepository(context);
    }

    public async Task<int> SaveChangesAsync() =>
        await _context.SaveChangesAsync();

    public void Dispose() =>
        _context.Dispose();
}
