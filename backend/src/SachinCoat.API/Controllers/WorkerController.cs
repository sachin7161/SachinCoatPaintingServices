using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkerController : ControllerBase
{
    private readonly IWorkerService _workerService;

    public WorkerController(IWorkerService workerService)
    {
        _workerService = workerService;
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _workerService.GetAllAsync();
        return Ok(result);
    }

    // GET AVAILABLE WORKERS
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable()
    {
        var result = await _workerService.GetAvailableAsync();
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _workerService.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "Worker not found." });

        return Ok(result);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(WorkerCreateDto dto)
    {
        try
        {
            var result = await _workerService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.WorkerId },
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
        WorkerUpdateDto dto)
    {
        try
        {
            var result = await _workerService.UpdateAsync(id, dto);

            if (result == null)
                return NotFound(new { message = "Worker not found." });

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // SOFT DELETE
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _workerService.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Worker not found." });

        return Ok(new { message = "Worker deleted successfully." });
    }
}