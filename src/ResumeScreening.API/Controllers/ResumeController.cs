using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;

namespace ResumeScreening.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Candidate")]
public class ResumeController : ControllerBase
{
    private readonly IResumeService _resumeService;

    public ResumeController(IResumeService resumeService)
    {
        _resumeService = resumeService;
    }

    /// <summary>
    /// Upload a PDF resume (replaces existing if any)
    /// </summary>
    [HttpPost("upload")]
    [ProducesResponseType(typeof(ResumeResponseDto), 200)]
    [ProducesResponseType(400)]
    [RequestSizeLimit(10 * 1024 * 1024)] // 10MB
    public async Task<IActionResult> Upload(IFormFile file)
    {
        var userId = GetUserId();
        var result = await _resumeService.UploadResumeAsync(userId, file);
        return Ok(result);
    }

    /// <summary>
    /// Get the current user's resume
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ResumeResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetMyResume()
    {
        var userId = GetUserId();
        var result = await _resumeService.GetResumeAsync(userId);
        if (result == null) return NotFound(new { message = "No resume uploaded yet." });
        return Ok(result);
    }

    /// <summary>
    /// Get a specific resume by ID (for recruiters viewing candidate resumes)
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Roles = "Candidate,Recruiter")]
    [ProducesResponseType(typeof(ResumeResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _resumeService.GetResumeByIdAsync(id);
        if (result == null) return NotFound(new { message = "Resume not found." });
        return Ok(result);
    }

    /// <summary>
    /// Delete the current user's resume
    /// </summary>
    [HttpDelete]
    [ProducesResponseType(200)]
    public async Task<IActionResult> Delete()
    {
        var userId = GetUserId();
        await _resumeService.DeleteResumeAsync(userId);
        return Ok(new { message = "Resume deleted successfully." });
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
