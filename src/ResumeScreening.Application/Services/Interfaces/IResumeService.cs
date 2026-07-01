using Microsoft.AspNetCore.Http;
using ResumeScreening.Application.DTOs;

namespace ResumeScreening.Application.Services.Interfaces;

public interface IResumeService
{
    Task<ResumeResponseDto> UploadResumeAsync(Guid userId, IFormFile file);
    Task<ResumeResponseDto?> GetResumeAsync(Guid userId);
    Task<ResumeResponseDto?> GetResumeByIdAsync(Guid resumeId);
    Task DeleteResumeAsync(Guid userId);
}
