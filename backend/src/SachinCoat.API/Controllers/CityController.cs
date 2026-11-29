
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;
[Authorize]

[ApiController]
[Route("api/[controller]")]
public class CityController : ControllerBase
{
    private readonly ICityService _cityService;

    public CityController(ICityService cityService)
    {
        _cityService = cityService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cities = await _cityService.GetAllAsync();

        return Ok(cities);
    }

    [HttpGet("{cityId:int}")]
    public async Task<IActionResult> GetById(int cityId)
    {
        var city = await _cityService.GetByIdAsync(cityId);

        if (city == null)
        {
            return NotFound(new
            {
                message = "City not found."
            });
        }

        return Ok(city);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCityDto request)
    {
        try
        {
            var city = await _cityService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { cityId = city.CityId },
                city);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPut("{cityId:int}")]
    public async Task<IActionResult> Update(
        int cityId,
        [FromBody] UpdateCityDto request)
    {
        if (request.CityId != cityId)
        {
            return BadRequest(new
            {
                message = "Route CityId and request CityId must match."
            });
        }

        try
        {
            var city = await _cityService.UpdateAsync(
                cityId,
                request);

            if (city == null)
            {
                return NotFound(new
                {
                    message = "City not found."
                });
            }

            return Ok(city);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    [HttpDelete("{cityId:int}")]
    public async Task<IActionResult> Delete(int cityId)
    {
        var deleted = await _cityService.DeleteAsync(cityId);

        if (!deleted)
        {
            return NotFound(new
            {
                message = "City not found."
            });
        }

        return Ok(new
        {
            message = "City deactivated successfully."
        });
    }
}
