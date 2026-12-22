using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;
    private readonly IMediaFileService _mediaFileService;

    public ProjectController(
        IProjectService projectService,
        IMediaFileService mediaFileService)
    {
        _projectService = projectService;
        _mediaFileService = mediaFileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var projects = await _projectService.GetAllAsync();
        return Ok(projects);
    }

    [AllowAnonymous]
    [HttpGet("public-portfolio")]
    public async Task<IActionResult> GetPublicPortfolio()
    {
        var projects = await _projectService.GetPublicPortfolioAsync();
        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _projectService.GetByIdAsync(id);

        if (project == null)
            return NotFound(new { message = "Project not found." });

        return Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProjectCreateDto dto)
    {
        try
        {
            var project = await _projectService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = project.ProjectId },
                project);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        ProjectUpdateDto dto)
    {
        try
        {
            var project = await _projectService.UpdateAsync(id, dto);

            if (project == null)
                return NotFound(new { message = "Project not found." });

            return Ok(project);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}/image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(21 * 1024 * 1024)]
    public async Task<IActionResult> UpdateImage(
        int id,
        [FromForm] IFormFile image)
    {
        var existingProject = await _projectService.GetByIdAsync(id);
        if (existingProject == null)
            return NotFound(new { message = "Project not found." });

        try
        {
            var uploadedImage = await _mediaFileService
                .CreateProjectImageAsync(image);
            var project = await _projectService.UpdateImageAsync(
                id,
                uploadedImage.FileUrl);

            if (project == null)
                return NotFound(new { message = "Project not found." });

            return Ok(project);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _projectService.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Project not found." });

        return Ok(new { message = "Project deleted successfully." });
    }
}