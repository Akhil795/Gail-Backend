using GailAMS.Application.Common;
using GailAMS.Application.DTOs.PM;
using Microsoft.AspNetCore.Http;

namespace GailAMS.Application.Interfaces;

public interface IPmActivityService
{
    Task<ApiResponse<List<PmActivityDto>>> GetAllAsync(PagedRequest request, int? employeeId, int? pmId);
    Task<ApiResponse<PmActivityDto>> CreateAsync(CreatePmActivityRequest request, IFormFile? report);
    Task<ApiResponse<List<PmActivityDto>>> GetPrintFormatAsync(int employeeId);
}
