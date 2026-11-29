using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MediaFileController : ControllerBase
{
    private readonly IMediaFileService _mediaFileService;

    public MediaFileController(IMediaFileService mediaFileService)
    {
        _mediaFileService = mediaFileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediaFileService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediaFileService.GetByIdAsync(id);

        if (result == null)
            return NotFound(new
            {
                message = "Media file not found."
            });

        return Ok(result);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(21 * 1024 * 1024)]
    public async Task<IActionResult> Create(
        [FromForm] MediaFileCreateDto dto)
    {
        var result = await _mediaFileService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.MediaFileId },
            result);
    }

    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(21 * 1024 * 1024)]
    public async Task<IActionResult> Update(
        int id,
        [FromForm] MediaFileUpdateDto dto)
    {
        var result = await _mediaFileService.UpdateAsync(id, dto);

        if (!result)
            return NotFound(new
            {
                message = "Media file not found."
            });

        return Ok(new
        {
            message = "Media file updated successfully."
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediaFileService.DeleteAsync(id);

        if (!result)
            return NotFound(new
            {
                message = "Media file not found."
            });

        return Ok(new
        {
            message = "Media file deleted successfully."
        });
    }
}