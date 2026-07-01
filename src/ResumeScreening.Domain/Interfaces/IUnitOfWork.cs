namespace ResumeScreening.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IResumeRepository Resumes { get; }
    ISkillRepository Skills { get; }
    IJobRepository Jobs { get; }
    IApplicationRepository Applications { get; }
    Task<int> SaveChangesAsync();
}
