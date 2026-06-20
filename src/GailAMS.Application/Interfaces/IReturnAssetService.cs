using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using Microsoft.AspNetCore.Http;

namespace GailAMS.Application.Interfaces;

public interface IReturnAssetService
{
    Task<ApiResponse<List<ReturnAssetDto>>> GetAllAsync(PagedRequest request, int? employmentTypeId, int? employeeId);
    Task<ApiResponse<ReturnAssetDto>> GetByIdAsync(int id);
    Task<ApiResponse<ReturnAssetDto>> CreateAsync(CreateReturnAssetRequest request);
    Task<ApiResponse<bool>> UploadReceiptAsync(int id, IFormFile file);
    Task<ApiResponse<ReturnAssetDto>> GetPrintReceiptAsync(int id);
}
