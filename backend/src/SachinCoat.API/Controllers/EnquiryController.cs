using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnquiryController : ControllerBase
{
    private readonly IEnquiryService _service;

    public EnquiryController(IEnquiryService service)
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

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound(new
            {
                message = "Enquiry not found."
            });

        return Ok(result);
    }

    // CREATE
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create(
        [FromBody] EnquiryCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result == null)
            return BadRequest(new
            {
                message = "Invalid ClientId, ServiceId or LocationId."
            });

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.EnquiryId },
            result);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] EnquiryUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        if (result == null)
            return BadRequest(new
            {
                message = "Enquiry not found or one of the supplied reference IDs is invalid."
            });

        return Ok(result);
    }

    // SOFT DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound(new
            {
                message = "Enquiry not found."
            });

        return Ok(new
        {
            message = "Enquiry deleted successfully."
        });
    }
}