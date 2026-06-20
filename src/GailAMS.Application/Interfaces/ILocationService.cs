using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Location;

namespace GailAMS.Application.Interfaces;

public interface ILocationService
{
    Task<ApiResponse<List<LocationDto>>> GetAllAsync(PagedRequest request, string? state, int? storeId);
    Task<ApiResponse<LocationDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<LocationDto>>> GetDropdownAsync();
    Task<ApiResponse<LocationDto>> CreateAsync(CreateLocationRequest request);
    Task<ApiResponse<LocationDto>> UpdateAsync(int id, UpdateLocationRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
