using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Employee;

namespace GailAMS.Application.Interfaces;

public interface IEmploymentTypeService
{
    Task<ApiResponse<List<EmploymentTypeDto>>> GetAllAsync(PagedRequest request);
    Task<ApiResponse<List<EmploymentTypeDto>>> GetDropdownAsync();
    Task<ApiResponse<EmploymentTypeDto>> CreateAsync(CreateEmploymentTypeRequest request);
    Task<ApiResponse<EmploymentTypeDto>> UpdateAsync(int id, UpdateEmploymentTypeRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
