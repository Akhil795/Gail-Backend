using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;

namespace GailAMS.Application.Interfaces;

public interface IPermissionService
{
    Task<ApiResponse<List<PermissionDto>>> GetAllAsync();
}
