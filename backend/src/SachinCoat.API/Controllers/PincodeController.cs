
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PincodeController : ControllerBase
{
    private readonly IPincodeService _pincodeService;

    public PincodeController(IPincodeService pincodeService)
    {
        _pincodeService = pincodeService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _pincodeService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pincode = await _pincodeService.GetByIdAsync(id);

        if (pincode == null)
            return NotFound(new { message = "Pincode not found." });

        return Ok(pincode);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PincodeCreateDto dto)
    {
        try
        {
            var pincode = await _pincodeService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = pincode.PincodeId },
                pincode);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PincodeUpdateDto dto)
    {
        try
        {
            var updated = await _pincodeService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Pincode not found." });

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pincodeService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Pincode not found." });

        return NoContent();
    }
}
