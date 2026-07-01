using ResumeScreening.Application.DTOs;

namespace ResumeScreening.Application.Services.Interfaces;

public interface IMatchingService
{
    Task<MatchResultDto> CalculateMatchAsync(Guid resumeId, Guid jobId);
    decimal CalculateWeightedSkillScore(
        IEnumerable<string> candidateSkills,
        IEnumerable<(string SkillName, int Weight, bool IsRequired)> jobSkills);
}
