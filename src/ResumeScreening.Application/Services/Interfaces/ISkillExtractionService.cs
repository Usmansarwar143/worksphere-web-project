namespace ResumeScreening.Application.Services.Interfaces;

public interface ISkillExtractionService
{
    Task<List<int>> ExtractSkillsAsync(string text);
}
