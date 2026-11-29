using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessMediaController : ControllerBase
{
    private readonly IBusinessMediaService _service;

    public BusinessMediaController(IBusinessMediaService service)
    {
        _service = service;
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    // GET BY BUSINESS PROFILE ID
    [HttpGet("business/{businessProfileId:int}")]
    public async Task<IActionResult> GetByBusinessProfileId(int businessProfileId)
    {
        var result = await _service.GetByBusinessProfileIdAsync(businessProfileId);
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Business media not found." });

        return Ok(result);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] BusinessMediaCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);

            if (result == null)
                return BadRequest(new
                {
                    message = "Invalid BusinessProfileId or MediaFileId. Make sure both records exist and are active."
                });

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.BusinessMediaId },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BusinessMediaUpdateDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result == null)
                return NotFound(new
                {
                    message = "Business media, BusinessProfile or MediaFile not found."
                });

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Business media not found." });

        return Ok(new { message = "Business media deleted successfully." });
    }
}