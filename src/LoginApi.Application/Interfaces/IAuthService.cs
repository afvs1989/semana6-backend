using LoginApi.Application.DTOs;

namespace LoginApi.Application.Interfaces;

public interface IAuthService
{
    Task<(bool Success, LoginResponse? Response, string? Error)> LoginAsync(LoginRequest request);
    Task LogoutAsync();
    Task<AuthStatusResponse> GetStatusAsync();
}
