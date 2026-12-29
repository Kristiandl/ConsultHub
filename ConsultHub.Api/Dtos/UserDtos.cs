using System.ComponentModel.DataAnnotations;
using ConsultHub.Api.Models;

namespace ConsultHub.Api.Dtos;

public record UserDto(int Id, string Name, string Email, UserRole Role);