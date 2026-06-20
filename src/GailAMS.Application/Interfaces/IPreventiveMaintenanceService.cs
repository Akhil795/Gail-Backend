using GailAMS.Application.Common;
using GailAMS.Application.DTOs.PM;

namespace GailAMS.Application.Interfaces;

public interface IPreventiveMaintenanceService
{
    Task<ApiResponse<List<PreventiveMaintenanceDto>>> GetAllAsync(PagedRequest request);
    Task<ApiResponse<PreventiveMaintenanceDto>> GetByIdAsync(int id);
    Task<ApiResponse<PreventiveMaintenanceDto>> CreateAsync(CreatePreventiveMaintenanceRequest request);
    Task<ApiResponse<PreventiveMaintenanceDto>> UpdateAsync(int id, UpdatePreventiveMaintenanceRequest request);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
