using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using Microsoft.AspNetCore.Http;

namespace GailAMS.Application.Interfaces;

public interface IIssueAssetService
{
    Task<ApiResponse<List<IssueAssetDto>>> GetAllAsync(PagedRequest request, int? employmentTypeId, int? employeeId);
    Task<ApiResponse<IssueAssetDto>> GetByIdAsync(int id);
    Task<ApiResponse<IssueAssetDto>> CreateAsync(CreateIssueAssetRequest request);
    Task<ApiResponse<bool>> UploadRequisitionAsync(int id, IFormFile file);
    Task<ApiResponse<bool>> UploadReceiptAsync(int id, IFormFile file);
    Task<ApiResponse<List<PendingAssetDto>>> GetPendingAsync(int employmentTypeId, int employeeId);
    Task<ApiResponse<IssueAssetDto>> GetPrintReceiptAsync(int id);
}
