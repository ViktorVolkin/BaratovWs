using UsersService.Application.DTOs;

namespace UsersService.Application.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(InputRegisterDto dto, string? ip, string userAgent);
    Task<AuthResult> LoginAsync(InputLoginDto dto, string? ip, string userAgent);
    Task<UserResponseDTO> GetProfileAsync(Guid userId);
    Task<AuthResult> RefreshTokenAsync(string refreshToken, string? ip, string userAgent);
    Task<bool> LogoutAsync(string? refreshToken);
}

public record AuthResult(
    bool Success,
    string? Code,
    string? AccessToken,
    string? RefreshToken,
    TimeSpan CookieDuration,
    UserResponseDTO? Data
);