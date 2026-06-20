using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;
using GailAMS.Application.Interfaces;
using GailAMS.Infrastructure.Data;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class PermissionService(MongoDbContext db) : IPermissionService
{
    public async Task<ApiResponse<List<PermissionDto>>> GetAllAsync()
    {
        var items = await db.Permissions.Find(_ => true)
            .SortBy(p => p.Module).ThenBy(p => p.Name)
            .ToListAsync();
        return ApiResponse<List<PermissionDto>>.Ok(
            items.Select(p => new PermissionDto { Id = p.Id, Name = p.Name, Module = p.Module }).ToList());
    }
}
