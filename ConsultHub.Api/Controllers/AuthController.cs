using ConsultHub.Api.Dtos;
using ConsultHub.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConsultHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
    {
        var result = await _service.RegisterAsync(dto);
        if (result.Error == ServiceError.Conflict)
        {
            return Conflict(result.Message);
        }

        return CreatedAtAction("GetById", "Users", new { id = result.Value!.Id }, result.Value);
    }
}