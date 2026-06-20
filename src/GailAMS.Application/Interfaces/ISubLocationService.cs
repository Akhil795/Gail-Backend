using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Location;

namespace GailAMS.Application.Interfaces;

public interface ISubLocationService
{
    Task<ApiResponse<List<SubLocationDto>>> GetAllAsync(PagedRequest request, int? locationId);
    Task<ApiResponse<List<SubLocationDto>>> GetDropdownAsync(int? locationId);
    Task<ApiResponse<SubLocationDto>> CreateAsync(CreateSubLocationRequest request);
    Task<ApiResponse<SubLocationDto>> UpdateAsync(int id, UpdateSubLocationRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
