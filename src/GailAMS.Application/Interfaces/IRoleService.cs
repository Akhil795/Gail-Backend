using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;

namespace GailAMS.Application.Interfaces;

public interface IRoleService
{
    Task<ApiResponse<List<RoleDto>>> GetAllAsync(PagedRequest request);
    Task<ApiResponse<RoleDetailDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<RoleDto>>> GetDropdownAsync();
    Task<ApiResponse<RoleDto>> CreateAsync(CreateRoleRequest request);
    Task<ApiResponse<RoleDto>> UpdateAsync(int id, UpdateRoleRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<List<PermissionDto>>> GetPermissionsAsync(int roleId);
    Task<ApiResponse<bool>> SetPermissionsAsync(int roleId, SetRolePermissionsRequest request);
}
