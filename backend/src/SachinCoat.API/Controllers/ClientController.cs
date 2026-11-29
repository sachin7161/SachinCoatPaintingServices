using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientController : ControllerBase
{
    private readonly IClientService _service;

    public ClientController(IClientService service)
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
            return NotFound(new { message = "Client not found." });

        return Ok(result);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClientCreateDto dto)
    {
        var result = await _service.CreateAsync(dto);

        if (result == null)
            return BadRequest(new
            {
                message = "Invalid LocationId. Location does not exist."
            });

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.ClientId },
            result);
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClientUpdateDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        if (result == null)
            return BadRequest(new
            {
                message = "Client not found or invalid LocationId."
            });

        return Ok(result);
    }

    // DELETE - SOFT DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Client not found." });

        return Ok(new
        {
            message = "Client deleted successfully."
        });
    }
}