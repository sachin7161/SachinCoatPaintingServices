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
        var result = await _pincodeService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _pincodeService.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Pincode not found." });

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PincodeCreateDto dto)
    {
        var result = await _pincodeService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.PincodeId },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PincodeUpdateDto dto)
    {
        var result = await _pincodeService.UpdateAsync(id, dto);

        if (!result)
            return NotFound(new { message = "Pincode not found." });

        return Ok(new { message = "Pincode updated successfully." });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _pincodeService.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Pincode not found." });

        return Ok(new { message = "Pincode deleted successfully." });
    }
}