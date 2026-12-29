using ConsultHub.Api.Dtos;

namespace ConsultHub.Api.Services;

public interface IAuthService
{
    Task<ServiceResult<UserDto>> RegisterAsync(RegisterDto dto);

    Task<LoginResponseDto?> LoginAsync(LoginDto dto);
}