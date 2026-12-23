using System.ComponentModel.DataAnnotations;
using ConsultHub.Api.Models;

namespace ConsultHub.Api.Dtos;

public record UserDto(int Id, string Name, string Email, UserRole Role);

public record CreateUserDto(
    [Required, StringLength(100, MinimumLength = 1)] string Name,
    [Required, EmailAddress] string Email,
    UserRole Role);