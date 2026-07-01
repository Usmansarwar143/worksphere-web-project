using Microsoft.EntityFrameworkCore;
using ResumeScreening.Domain.Entities;

namespace ResumeScreening.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<ResumeSkill> ResumeSkills => Set<ResumeSkill>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobSkill> JobSkills => Set<JobSkill>();
    public DbSet<Domain.Entities.Application> Applications => Set<Domain.Entities.Application>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).HasConversion<int>();
            entity.Property(e => e.ExperienceLevel).HasConversion<int>();

            entity.HasOne(e => e.Resume)
                .WithOne(r => r.User)
                .HasForeignKey<Resume>(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Resume configuration
        modelBuilder.Entity<Resume>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).HasMaxLength(500).IsRequired();
            entity.Property(e => e.FilePath).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.ExtractedText).HasColumnType("nvarchar(max)");
            entity.HasIndex(e => e.UserId).IsUnique();
        });

        // Skill configuration
        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // ResumeSkill (many-to-many join table)
        modelBuilder.Entity<ResumeSkill>(entity =>
        {
            entity.HasKey(e => new { e.ResumeId, e.SkillId });

            entity.HasOne(e => e.Resume)
                .WithMany(r => r.ResumeSkills)
                .HasForeignKey(e => e.ResumeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Skill)
                .WithMany(s => s.ResumeSkills)
                .HasForeignKey(e => e.SkillId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Job configuration
        modelBuilder.Entity<Job>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.ExperienceLevel).HasConversion<int>();

            entity.HasOne(e => e.Recruiter)
                .WithMany(u => u.PostedJobs)
                .HasForeignKey(e => e.RecruiterId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // JobSkill (many-to-many join table with weight)
        modelBuilder.Entity<JobSkill>(entity =>
        {
            entity.HasKey(e => new { e.JobId, e.SkillId });

            entity.HasOne(e => e.Job)
                .WithMany(j => j.JobSkills)
                .HasForeignKey(e => e.JobId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Skill)
                .WithMany(s => s.JobSkills)
                .HasForeignKey(e => e.SkillId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.Weight).HasDefaultValue(1);
            entity.Property(e => e.IsRequired).HasDefaultValue(true);
        });

        // Application configuration
        modelBuilder.Entity<Domain.Entities.Application>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MatchScore).HasColumnType("decimal(5,2)");
            entity.Property(e => e.MatchedSkillsJson).HasColumnType("nvarchar(max)");
            entity.Property(e => e.MissingSkillsJson).HasColumnType("nvarchar(max)");
            entity.Property(e => e.Status).HasConversion<int>();

            entity.HasOne(e => e.Candidate)
                .WithMany(u => u.Applications)
                .HasForeignKey(e => e.CandidateId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(e => e.JobId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Resume)
                .WithMany(r => r.Applications)
                .HasForeignKey(e => e.ResumeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate applications
            entity.HasIndex(e => new { e.CandidateId, e.JobId }).IsUnique();
        });
    }
}
