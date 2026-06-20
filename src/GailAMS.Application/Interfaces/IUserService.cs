using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;

namespace GailAMS.Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<List<UserDto>>> GetAllAsync(PagedRequest request);
    Task<ApiResponse<UserDto>> GetByIdAsync(int id);
    Task<ApiResponse<UserDto>> CreateAsync(CreateUserRequest request);
    Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<bool>> ToggleStatusAsync(int id);
    Task<ApiResponse<string>> GetPasswordAsync(int id);
}
