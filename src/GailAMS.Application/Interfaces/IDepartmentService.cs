using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;

namespace GailAMS.Application.Interfaces;

public interface IDepartmentService
{
    Task<ApiResponse<List<DepartmentDto>>> GetAllAsync(PagedRequest request);
    Task<ApiResponse<List<DepartmentDto>>> GetDropdownAsync();
    Task<ApiResponse<DepartmentDto>> CreateAsync(CreateDepartmentRequest request);
    Task<ApiResponse<DepartmentDto>> UpdateAsync(int id, UpdateDepartmentRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
