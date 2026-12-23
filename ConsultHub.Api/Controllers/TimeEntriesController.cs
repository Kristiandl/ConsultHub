using ConsultHub.Api.Data;
using ConsultHub.Api.Dtos;
using ConsultHub.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConsultHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimeEntriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public TimeEntriesController(AppDbContext db)
    {
        _db = db;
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

        var query = _db.TimeEntries.AsQueryable();

        if (userId.HasValue)
        {
            query = query.Where(t => t.UserId == userId.Value);
        }

        if (from.HasValue)
        {
            query = query.Where(t => t.Date >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(t => t.Date <= to.Value);
        }

        var entries = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Select(t => new TimeEntryDto(
                t.Id,
                t.UserId,
                t.User.Name,
                t.ProjectId,
                t.Project.Name,
                t.Date,
                t.Hours,
                t.Note,
                t.CreatedAt))
            .ToListAsync();

        return Ok(entries);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TimeEntryDto>> GetById(int id)
    {
        var entry = await _db.TimeEntries
            .Where(t => t.Id == id)
            .Select(t => new TimeEntryDto(
                t.Id,
                t.UserId,
                t.User.Name,
                t.ProjectId,
                t.Project.Name,
                t.Date,
                t.Hours,
                t.Note,
                t.CreatedAt))
            .FirstOrDefaultAsync();

        if (entry is null)
        {
            return NotFound();
        }

        return Ok(entry);
    }

    [HttpPost]
    public async Task<ActionResult<TimeEntryDto>> Create(CreateTimeEntryDto dto)
    {
        var user = await _db.Users.FindAsync(dto.UserId);
        if (user is null)
        {
            return BadRequest($"Brugeren med id {dto.UserId} findes ikke.");
        }

        var project = await _db.Projects.FindAsync(dto.ProjectId);
        if (project is null)
        {
            return BadRequest($"Projektet med id {dto.ProjectId} findes ikke.");
        }

        var entry = new TimeEntry
        {
            UserId = user.Id,
            ProjectId = project.Id,
            Date = dto.Date,
            Hours = dto.Hours,
            Note = dto.Note
        };

        _db.TimeEntries.Add(entry);
        await _db.SaveChangesAsync();

        var result = new TimeEntryDto(
            entry.Id,
            user.Id,
            user.Name,
            project.Id,
            project.Name,
            entry.Date,
            entry.Hours,
            entry.Note,
            entry.CreatedAt);

        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, result);
    }
}