using ConsultHub.Api.Dtos;
using ConsultHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConsultHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimeEntriesController : ControllerBase
{
    private readonly ITimeEntryService _service;

    public TimeEntriesController(ITimeEntryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<TimeEntryDto>>> GetAll(
        [FromQuery] int? userId,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to)
    {
        if (from.HasValue && to.HasValue && from > to)
        {
            return BadRequest("'from' må ikke ligge efter 'to'.");
        }

        var entries = await _service.GetAllAsync(userId, from, to);
        return Ok(entries);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TimeEntryDto>> GetById(int id)
    {
        var entry = await _service.GetByIdAsync(id);
        if (entry is null)
        {
            return NotFound();
        }

        return Ok(entry);
    }

    [HttpPost]
    public async Task<ActionResult<TimeEntryDto>> Create(CreateTimeEntryDto dto)
    {
        var result = await _service.CreateAsync(dto);
        if (result.Error != ServiceError.None)
        {
            return ErrorResponse(result.Error, result.Message);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TimeEntryDto>> Update(int id, UpdateTimeEntryDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        if (result.Error != ServiceError.None)
        {
            return ErrorResponse(result.Error, result.Message);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    // Oversætter servicens fejltype til den rigtige HTTP-statuskode
    private ActionResult ErrorResponse(ServiceError error, string? message)
    {
        return error switch
        {
            ServiceError.NotFound => NotFound(message),
            _ => BadRequest(message)
        };
    }
}