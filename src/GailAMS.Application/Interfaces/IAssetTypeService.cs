using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using Microsoft.AspNetCore.Http;

namespace GailAMS.Application.Interfaces;

public interface IAssetTypeService
{
    Task<ApiResponse<List<AssetTypeDto>>> GetAllAsync(PagedRequest request);
    Task<ApiResponse<AssetTypeDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<AssetTypeDto>>> GetDropdownAsync();
    Task<ApiResponse<List<string>>> GetDistinctNamesAsync();
    Task<ApiResponse<List<string>>> GetDistinctMakesAsync(string typeName);
    Task<ApiResponse<List<string>>> GetDistinctModelsAsync(string typeName, string make);
    Task<ApiResponse<AssetTypeDto>> CreateAsync(CreateAssetTypeRequest request, IFormFile? image, IFormFile? document);
    Task<ApiResponse<AssetTypeDto>> UpdateAsync(int id, UpdateAssetTypeRequest request, IFormFile? image, IFormFile? document);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
