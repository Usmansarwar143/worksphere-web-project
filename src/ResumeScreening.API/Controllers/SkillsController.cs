using Microsoft.AspNetCore.Mvc;
using ResumeScreening.Application.DTOs;
using ResumeScreening.Domain.Interfaces;

namespace ResumeScreening.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly ISkillRepository _skillRepository;

    public SkillsController(ISkillRepository skillRepository)
    {
        _skillRepository = skillRepository;
    }

    /// <summary>
    /// Get all skills
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SkillDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var skills = await _skillRepository.GetAllAsync();
        var result = skills.Select(s => new SkillDto
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category
        });
        return Ok(result);
    }

    /// <summary>
    /// Get all skill categories with their skills
    /// </summary>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<SkillCategoryDto>), 200)]
    public async Task<IActionResult> GetCategories()
    {
        var skills = await _skillRepository.GetAllAsync();
        var grouped = skills.GroupBy(s => s.Category).Select(g => new SkillCategoryDto
        {
            Category = g.Key,
            Skills = g.Select(s => new SkillDto
            {
                Id = s.Id,
                Name = s.Name,
                Category = s.Category
            }).ToList()
        });
        return Ok(grouped);
    }

    /// <summary>
    /// Get skills by category
    /// </summary>
    [HttpGet("category/{category}")]
    [ProducesResponseType(typeof(IEnumerable<SkillDto>), 200)]
    public async Task<IActionResult> GetByCategory(string category)
    {
        var skills = await _skillRepository.GetByCategoryAsync(category);
        var result = skills.Select(s => new SkillDto
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category
        });
        return Ok(result);
    }
}
