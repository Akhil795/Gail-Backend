using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using Microsoft.AspNetCore.Http;

namespace GailAMS.Application.Interfaces;

public interface IAssetService
{
    Task<ApiResponse<List<AssetDto>>> GetAllAsync(PagedRequest request, int? assetTypeId, int? storeId, string? status);
    Task<ApiResponse<AssetDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<AssetDto>>> GetAvailableAsync(int? assetTypeId, string? make, string? model);
    Task<ApiResponse<AssetDto>> CreateAsync(CreateAssetRequest request, IFormFile? assetImage, IFormFile? serialNoImage);
    Task<ApiResponse<AssetDto>> UpdateAsync(int id, UpdateAssetRequest request, IFormFile? assetImage, IFormFile? serialNoImage);
    Task<ApiResponse<bool>> DeleteAsync(int id);
    Task<ApiResponse<string>> GenerateBarcodeAsync(int id);
}
