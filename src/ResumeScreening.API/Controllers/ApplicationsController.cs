using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;

namespace ResumeScreening.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    /// <summary>
    /// Apply to a job (Candidate only). Auto-calculates match score.
    /// </summary>
    [HttpPost("apply")]
    [Authorize(Roles = "Candidate")]
    [ProducesResponseType(typeof(ApplicationResponseDto), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Apply([FromBody] ApplyDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var candidateId = GetUserId();
        var result = await _applicationService.ApplyAsync(candidateId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Get all applications for the current candidate
    /// </summary>
    [HttpGet("my-applications")]
    [Authorize(Roles = "Candidate")]
    [ProducesResponseType(typeof(IEnumerable<ApplicationResponseDto>), 200)]
    public async Task<IActionResult> GetMyApplications()
    {
        var candidateId = GetUserId();
        var result = await _applicationService.GetCandidateApplicationsAsync(candidateId);
        return Ok(result);
    }

    /// <summary>
    /// Get ranked candidates for a specific job (Recruiter only)
    /// </summary>
    [HttpGet("rankings/{jobId}")]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(typeof(IEnumerable<CandidateRankingDto>), 200)]
    public async Task<IActionResult> GetRankings(Guid jobId)
    {
        var recruiterId = GetUserId();
        var result = await _applicationService.GetRankedCandidatesAsync(jobId, recruiterId);
        return Ok(result);
    }

    /// <summary>
    /// Filter candidates for a job with advanced criteria (Recruiter only)
    /// </summary>
    [HttpGet("rankings/{jobId}/filter")]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(typeof(IEnumerable<CandidateRankingDto>), 200)]
    public async Task<IActionResult> FilterCandidates(
        Guid jobId,
        [FromQuery] decimal? minScore,
        [FromQuery] string? skill,
        [FromQuery] string? experienceLevel)
    {
        var recruiterId = GetUserId();
        var result = await _applicationService.FilterCandidatesAsync(
            jobId, recruiterId, minScore, skill, experienceLevel);
        return Ok(result);
    }

    /// <summary>
    /// Update application status (Recruiter only)
    /// </summary>
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(typeof(ApplicationResponseDto), 200)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateApplicationStatusDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var recruiterId = GetUserId();
        var result = await _applicationService.UpdateStatusAsync(id, recruiterId, dto);
        return Ok(result);
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
