using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IContactService _service;

    public ContactController(IContactService service)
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
                message = "Contact not found."
            });

        return Ok(result);
    }

    // CREATE
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] ContactCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result == null)
            return BadRequest(new
            {
                message = "Unable to create contact."
            });

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.ContactId },
            result);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ContactUpdateDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result == null)
                return NotFound(new
                {
                    message = "Contact not found."
                });

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // SOFT DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound(new
            {
                message = "Contact not found."
            });

        return Ok(new
        {
            message = "Contact deleted successfully."
        });
    }
}