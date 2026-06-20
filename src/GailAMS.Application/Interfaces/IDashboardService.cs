using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Dashboard;

namespace GailAMS.Application.Interfaces;

public interface IDashboardService
{
    Task<ApiResponse<DashboardStatsDto>> GetStatsAsync();
}
