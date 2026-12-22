using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;

namespace SachinCoat.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestimonialController : ControllerBase
{
    private readonly ITestimonialService _testimonialService;

    public TestimonialController(ITestimonialService testimonialService)
    {
        _testimonialService = testimonialService;
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _testimonialService.GetAllAsync();
        return Ok(result);
    }

    // GET APPROVED FOR PUBLIC WEBSITE
    [HttpGet("approved")]
    [AllowAnonymous]
    public async Task<IActionResult> GetApproved()
    {
        var result = await _testimonialService.GetApprovedAsync();
        return Ok(result);
    }

    // GET BY ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _testimonialService.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new
            {
                message = "Testimonial not found."
            });
        }

        return Ok(result);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] TestimonialCreateDto dto)
    {
        try
        {
            var result = await _testimonialService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.TestimonialId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    // UPDATE / APPROVE
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] TestimonialUpdateDto dto)
    {
        try
        {
            var result = await _testimonialService.UpdateAsync(id, dto);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Testimonial not found."
                });
            }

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
        var result = await _testimonialService.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new
            {
                message = "Testimonial not found."
            });
        }

        return Ok(new
        {
            message = "Testimonial deleted successfully."
        });
    }
}