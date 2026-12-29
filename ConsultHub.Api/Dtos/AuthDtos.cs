using System.ComponentModel.DataAnnotations;

namespace ConsultHub.Api.Dtos;

public record RegisterDto(
    [Required, StringLength(100, MinimumLength = 1)] string Name,
    [Required, EmailAddress] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password);

public record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record LoginResponseDto(string Token);