using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkerServiceAreaController : ControllerBase
{
    private readonly IWorkerServiceAreaService _service;

    public WorkerServiceAreaController(IWorkerServiceAreaService service)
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

    // GET ACTIVE
    [HttpGet("active")]
    public async Task<IActionResult> GetActive()
    {
        var result = await _service.GetActiveAsync();
        return Ok(result);
    }

    // GET BY WORKER ID
    [HttpGet("worker/{workerId:int}")]
    public async Task<IActionResult> GetByWorkerId(int workerId)
    {
        var result = await _service.GetByWorkerIdAsync(workerId);
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new
            {
                message = "Worker service area not found."
            });
        }

        return Ok(result);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] WorkerServiceAreaCreateDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.WorkerServiceAreaId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // UPDATE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] WorkerServiceAreaUpdateDto dto)
    {
        try
        {
            var result = await _service.UpdateAsync(id, dto);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Worker service area not found."
                });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new
            {
                message = "Worker service area not found."
            });
        }

        return Ok(new
        {
            message = "Worker service area deleted successfully."
        });
    }
}