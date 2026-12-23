using ConsultHub.Api.Data;
using ConsultHub.Api.Dtos;
using ConsultHub.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConsultHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll()
    {
        var projects = await _db.Projects
            .Select(p => new ProjectDto(p.Id, p.Name, p.CustomerId, p.Customer.Name))
            .ToListAsync();

        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id)
    {
        var project = await _db.Projects
            .Where(p => p.Id == id)
            .Select(p => new ProjectDto(p.Id, p.Name, p.CustomerId, p.Customer.Name))
            .FirstOrDefaultAsync();

        if (project is null)
        {
            return NotFound();
        }

        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectDto dto)
    {
        var customer = await _db.Customers.FindAsync(dto.CustomerId);
        if (customer is null)
        {
            return BadRequest($"Kunden med id {dto.CustomerId} findes ikke.");
        }

        var project = new Project
        {
            Name = dto.Name,
            CustomerId = customer.Id
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        var result = new ProjectDto(project.Id, project.Name, customer.Id, customer.Name);

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, result);
    }
}