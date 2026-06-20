using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Location;

namespace GailAMS.Application.Interfaces;

public interface IStoreService
{
    Task<ApiResponse<List<StoreDto>>> GetAllAsync(PagedRequest request, string? state);
    Task<ApiResponse<List<StoreDto>>> GetDropdownAsync();
    Task<ApiResponse<StoreDto>> CreateAsync(CreateStoreRequest request);
    Task<ApiResponse<StoreDto>> UpdateAsync(int id, UpdateStoreRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
