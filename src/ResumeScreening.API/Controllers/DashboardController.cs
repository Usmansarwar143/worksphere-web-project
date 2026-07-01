using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Application.Services.Interfaces;

namespace ResumeScreening.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Get recruiter dashboard analytics
    /// </summary>
    [HttpGet("recruiter")]
    [Authorize(Roles = "Recruiter")]
    [ProducesResponseType(typeof(RecruiterDashboardDto), 200)]
    public async Task<IActionResult> GetRecruiterDashboard()
    {
        var recruiterId = GetUserId();
        var result = await _dashboardService.GetRecruiterDashboardAsync(recruiterId);
        return Ok(result);
    }

    /// <summary>
    /// Get candidate dashboard analytics
    /// </summary>
    [HttpGet("candidate")]
    [Authorize(Roles = "Candidate")]
    [ProducesResponseType(typeof(CandidateDashboardDto), 200)]
    public async Task<IActionResult> GetCandidateDashboard()
    {
        var candidateId = GetUserId();
        var result = await _dashboardService.GetCandidateDashboardAsync(candidateId);
        return Ok(result);
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
