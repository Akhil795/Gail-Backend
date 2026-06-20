using GailAMS.Application.DTOs.Auth;

namespace GailAMS.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<LoginResponse> GetMeAsync(int userId);
    Task ChangePasswordAsync(int userId, ChangePasswordRequest request);
}
