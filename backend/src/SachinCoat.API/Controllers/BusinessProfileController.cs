using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessProfileController : ControllerBase
{
    private readonly IBusinessProfileService _businessProfileService;

    public BusinessProfileController(
        IBusinessProfileService businessProfileService)
    {
        _businessProfileService = businessProfileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _businessProfileService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _businessProfileService.GetByIdAsync(id);

        if (result == null)
            return NotFound(new
            {
                message = "Business profile not found."
            });

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] BusinessProfileCreateDto dto)
    {
        var result = await _businessProfileService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.BusinessProfileId },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] BusinessProfileUpdateDto dto)
    {
        var result = await _businessProfileService.UpdateAsync(id, dto);

        if (!result)
            return NotFound(new
            {
                message = "Business profile not found."
            });

        return Ok(new
        {
            message = "Business profile updated successfully."
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _businessProfileService.DeleteAsync(id);

        if (!result)
            return NotFound(new
            {
                message = "Business profile not found."
            });

        return Ok(new
        {
            message = "Business profile deleted successfully."
        });
    }
}