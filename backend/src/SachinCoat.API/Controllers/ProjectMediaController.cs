using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectMediaController : ControllerBase
{
    private readonly IProjectMediaService _projectMediaService;

    public ProjectMediaController(IProjectMediaService projectMediaService)
    {
        _projectMediaService = projectMediaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _projectMediaService.GetAllAsync();
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("public-gallery")]
    public async Task<IActionResult> GetPublicGallery()
    {
        var result = await _projectMediaService.GetPublicGalleryAsync();
        return Ok(result);
    }

    [HttpGet("project/{projectId:int}")]
    public async Task<IActionResult> GetByProjectId(int projectId)
    {
        var result = await _projectMediaService.GetByProjectIdAsync(projectId);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _projectMediaService.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Project media not found." });

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProjectMediaCreateDto dto)
    {
        try
        {
            var result = await _projectMediaService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.ProjectMediaId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        ProjectMediaUpdateDto dto)
    {
        try
        {
            var result = await _projectMediaService.UpdateAsync(id, dto);

            if (result == null)
                return NotFound(new { message = "Project media not found." });

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _projectMediaService.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Project media not found." });

        return Ok(new { message = "Project media deleted successfully." });
    }
}