using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;

namespace ResumeScreening.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    /// <summary>
    /// Get all active jobs (candidates see match scores)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<JobListItemDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        Guid? candidateId = null;
        if (User.Identity?.IsAuthenticated == true && User.IsInRole("Candidate"))
            candidateId = GetUserId();

        var result = await _jobService.GetAllJobsAsync(candidateId);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific job by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(JobResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _jobService.GetJobByIdAsync(id);
        if (result == null) return NotFound(new { message = "Job not found." });
        return Ok(result);
    }

    /// <summary>
    /// Get jobs posted by the current recruiter
    /// </summary>
    [HttpGet("my-jobs")]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(typeof(IEnumerable<JobListItemDto>), 200)]
    public async Task<IActionResult> GetMyJobs()
    {
        var recruiterId = GetUserId();
        var result = await _jobService.GetRecruiterJobsAsync(recruiterId);
        return Ok(result);
    }

    /// <summary>
    /// Create a new job posting
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(typeof(JobResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] JobCreateDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var recruiterId = GetUserId();
        var result = await _jobService.CreateJobAsync(recruiterId, dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Update an existing job posting
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(typeof(JobResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JobUpdateDto dto)
    {
        var recruiterId = GetUserId();
        var result = await _jobService.UpdateJobAsync(id, recruiterId, dto);
        return Ok(result);
    }

    /// <summary>
    /// Delete a job posting
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(200)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var recruiterId = GetUserId();
        await _jobService.DeleteJobAsync(id, recruiterId);
        return Ok(new { message = "Job deleted successfully." });
    }

    /// <summary>
    /// Search jobs with filters
    /// </summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<JobListItemDto>), 200)]
    public async Task<IActionResult> Search(
        [FromQuery] string? keyword,
        [FromQuery] string? experienceLevel,
        [FromQuery] string? location)
    {
        var result = await _jobService.SearchJobsAsync(keyword, experienceLevel, location);
        return Ok(result);
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
