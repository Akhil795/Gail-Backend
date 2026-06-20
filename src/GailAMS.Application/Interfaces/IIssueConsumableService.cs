using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Consumable;
using Microsoft.AspNetCore.Http;

namespace GailAMS.Application.Interfaces;

public interface IIssueConsumableService
{
    Task<ApiResponse<List<IssueConsumableDto>>> GetAllAsync(PagedRequest request, int? employmentTypeId, int? employeeId);
    Task<ApiResponse<IssueConsumableDto>> GetByIdAsync(int id);
    Task<ApiResponse<IssueConsumableDto>> CreateAsync(CreateIssueConsumableRequest request);
    Task<ApiResponse<bool>> UploadRequisitionAsync(int id, IFormFile file);
    Task<ApiResponse<bool>> UploadReceiptAsync(int id, IFormFile file);
}
