using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Employee;

namespace GailAMS.Application.Interfaces;

public interface IEmployeeService
{
    Task<ApiResponse<List<EmployeeDto>>> GetAllAsync(PagedRequest request, int? employmentTypeId, int? locationId, int? subLocationId, int? departmentId, string? grade);
    Task<ApiResponse<EmployeeDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<EmployeeSearchDto>>> SearchAsync(string q);
    Task<ApiResponse<EmployeeDto>> CreateAsync(CreateEmployeeRequest request);
    Task<ApiResponse<EmployeeDto>> UpdateAsync(int id, UpdateEmployeeRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
