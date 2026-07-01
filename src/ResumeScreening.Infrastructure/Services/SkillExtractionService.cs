using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using ResumeScreening.Application.Services.Interfaces;
using ResumeScreening.Domain.Interfaces;

namespace ResumeScreening.Infrastructure.Services;

/// <summary>
/// Keyword-based skill extraction engine.
/// Matches resume text against a predefined skills dictionary from the database.
/// Designed to be extensible — can be replaced with NLP/AI-based extraction in the future.
/// </summary>
public class SkillExtractionService : ISkillExtractionService
{
    private readonly ISkillRepository _skillRepository;
    private readonly ILogger<SkillExtractionService> _logger;

    public SkillExtractionService(ISkillRepository skillRepository, ILogger<SkillExtractionService> logger)
    {
        _skillRepository = skillRepository;
        _logger = logger;
    }

    public async Task<List<int>> ExtractSkillsAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new List<int>();

        var allSkills = await _skillRepository.GetAllAsync();
        var matchedSkillIds = new List<int>();

        // Normalize the text for matching
        var normalizedText = NormalizeText(text);

        foreach (var skill in allSkills)
        {
            if (IsSkillPresent(normalizedText, skill.Name))
            {
                matchedSkillIds.Add(skill.Id);
            }
        }

        _logger.LogInformation("Extracted {Count} skills from text of {Length} characters",
            matchedSkillIds.Count, text.Length);

        return matchedSkillIds;
    }

    /// <summary>
    /// Check if a skill name is present in the text using word boundary matching.
    /// Handles multi-word skills (e.g., "Machine Learning", "ASP.NET Core").
    /// </summary>
    private bool IsSkillPresent(string normalizedText, string skillName)
    {
        // Handle special characters in skill names (e.g., C#, C++, .NET)
        var escapedSkill = Regex.Escape(skillName.ToLowerInvariant());

        // Use word boundary matching for accuracy
        // For short skill names (<=2 chars like "C#", "R"), require stricter matching
        string pattern;
        if (skillName.Length <= 2)
        {
            // Strict: require word boundaries on both sides
            pattern = $@"(?<![a-zA-Z]){escapedSkill}(?![a-zA-Z])";
        }
        else
        {
            // Standard: word boundary or start/end of string
            pattern = $@"\b{escapedSkill}\b";
        }

        try
        {
            return Regex.IsMatch(normalizedText, pattern, RegexOptions.IgnoreCase);
        }
        catch (RegexParseException)
        {
            // Fallback to simple contains for skills with problematic regex characters
            return normalizedText.Contains(skillName.ToLowerInvariant());
        }
    }

    private string NormalizeText(string text)
    {
        // Replace common separators with spaces
        text = text.Replace('\n', ' ').Replace('\r', ' ').Replace('\t', ' ');

        // Remove excessive whitespace
        text = Regex.Replace(text, @"\s+", " ");

        return text.ToLowerInvariant().Trim();
    }
}
