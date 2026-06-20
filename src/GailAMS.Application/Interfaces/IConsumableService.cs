using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Consumable;

namespace GailAMS.Application.Interfaces;

public interface IConsumableService
{
    Task<ApiResponse<List<ConsumableDto>>> GetAllAsync(PagedRequest request, int? assetTypeId, int? storeId);
    Task<ApiResponse<ConsumableDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<string>>> GetDistinctTypesAsync(int? assetTypeId);
    Task<ApiResponse<List<string>>> GetDistinctMakesAsync(int? assetTypeId, string? type);
    Task<ApiResponse<List<string>>> GetDistinctModelsAsync(int? assetTypeId, string? type, string? make);
    Task<ApiResponse<int>> GetStockInfoAsync(int consumableId);
    Task<ApiResponse<ConsumableDto>> CreateAsync(CreateConsumableRequest request);
    Task<ApiResponse<ConsumableDto>> UpdateAsync(int id, UpdateConsumableRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
