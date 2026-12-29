using ConsultHub.Api.Data;
using ConsultHub.Api.Dtos;
using ConsultHub.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ConsultHub.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AuthService(AppDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<ServiceResult<UserDto>> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            return ServiceResult<UserDto>.Fail(
                ServiceError.Conflict, $"Der findes allerede en bruger med e-mailen {email}.");
        }

        var user = new User { Name = dto.Name, Email = email, Role = UserRole.Consultant };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return ServiceResult<UserDto>.Ok(new UserDto(user.Id, user.Name, user.Email, user.Role));
    }
}