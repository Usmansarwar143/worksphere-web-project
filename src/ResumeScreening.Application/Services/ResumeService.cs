using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;
using ResumeScreening.Domain.Entities;
using ResumeScreening.Domain.Interfaces;

namespace ResumeScreening.Application.Services;

public class ResumeService : IResumeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPdfParserService _pdfParser;
    private readonly ISkillExtractionService _skillExtractor;
    private readonly ILogger<ResumeService> _logger;

    public ResumeService(
        IUnitOfWork unitOfWork,
        IPdfParserService pdfParser,
        ISkillExtractionService skillExtractor,
        ILogger<ResumeService> logger)
    {
        _unitOfWork = unitOfWork;
        _pdfParser = pdfParser;
        _skillExtractor = skillExtractor;
        _logger = logger;
    }

    public async Task<ResumeResponseDto> UploadResumeAsync(Guid userId, IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("No file uploaded.");

        if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only PDF files are accepted.");

        if (file.Length > 10 * 1024 * 1024) // 10MB limit
            throw new ArgumentException("File size exceeds the 10MB limit.");

        // Check if user already has a resume - replace it
        var existingResume = await _unitOfWork.Resumes.GetByUserIdAsync(userId);
        if (existingResume != null)
        {
            await _unitOfWork.Resumes.DeleteAsync(existingResume.Id);
            // Delete the old file
            if (File.Exists(existingResume.FilePath))
                File.Delete(existingResume.FilePath);
        }

        // Save file to disk
        var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", "Resumes");
        Directory.CreateDirectory(uploadsDir);
        var fileName = $"{userId}_{Guid.NewGuid():N}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        _logger.LogInformation("Resume file saved for user {UserId}: {FileName}", userId, fileName);

        // Extract text from PDF
        var extractedText = await _pdfParser.ExtractTextAsync(filePath);
        _logger.LogInformation("Extracted {CharCount} characters from resume", extractedText.Length);

        // Extract skills from text
        var skillIds = await _skillExtractor.ExtractSkillsAsync(extractedText);
        _logger.LogInformation("Extracted {SkillCount} skills from resume", skillIds.Count);

        // Create resume entity
        var resume = new Resume
        {
            UserId = userId,
            FileName = file.FileName,
            FilePath = filePath,
            ExtractedText = extractedText
        };

        foreach (var skillId in skillIds)
        {
            resume.ResumeSkills.Add(new ResumeSkill
            {
                ResumeId = resume.Id,
                SkillId = skillId
            });
        }

        await _unitOfWork.Resumes.AddAsync(resume);
        await _unitOfWork.SaveChangesAsync();

        return await MapToResponseDto(resume);
    }

    public async Task<ResumeResponseDto?> GetResumeAsync(Guid userId)
    {
        var resume = await _unitOfWork.Resumes.GetByUserIdAsync(userId);
        if (resume == null) return null;
        return await MapToResponseDto(resume);
    }

    public async Task<ResumeResponseDto?> GetResumeByIdAsync(Guid resumeId)
    {
        var resume = await _unitOfWork.Resumes.GetByIdAsync(resumeId);
        if (resume == null) return null;
        return await MapToResponseDto(resume);
    }

    public async Task DeleteResumeAsync(Guid userId)
    {
        var resume = await _unitOfWork.Resumes.GetByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("No resume found.");

        if (File.Exists(resume.FilePath))
            File.Delete(resume.FilePath);

        await _unitOfWork.Resumes.DeleteAsync(resume.Id);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<ResumeResponseDto> MapToResponseDto(Resume resume)
    {
        var skills = new List<SkillDto>();
        foreach (var rs in resume.ResumeSkills)
        {
            var skill = rs.Skill ?? await _unitOfWork.Skills.GetByIdAsync(rs.SkillId);
            if (skill != null)
            {
                skills.Add(new SkillDto
                {
                    Id = skill.Id,
                    Name = skill.Name,
                    Category = skill.Category
                });
            }
        }

        return new ResumeResponseDto
        {
            Id = resume.Id,
            FileName = resume.FileName,
            UploadedAt = resume.UploadedAt,
            ExtractedSkills = skills,
            TotalSkillsFound = skills.Count
        };
    }
}
