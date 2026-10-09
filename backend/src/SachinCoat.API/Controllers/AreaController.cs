
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.Interfaces;
using SachinCoat.Application.DTOs;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AreaController : ControllerBase
{
    private readonly IAreaService _areaService;

    public AreaController(IAreaService areaService)
    {
        _areaService = areaService;
    }

    // GET: api/Area
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var areas = await _areaService.GetAllAsync();
        return Ok(areas);
    }

    // GET: api/Area/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var area = await _areaService.GetByIdAsync(id);

        if (area == null)
            return NotFound(new { message = "Area not found." });

        return Ok(area);
    }

    // POST: api/Area
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] AreaCreateDto dto)
    {
        try
        {
            var area = await _areaService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = area.AreaId },
                area);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/Area/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] AreaUpdateDto dto)
    {
        try
        {
            var updated = await _areaService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound(new { message = "Area not found." });

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/Area/1 (Soft Delete)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _areaService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Area not found." });

        return NoContent();
    }
}
