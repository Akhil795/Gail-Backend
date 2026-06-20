using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class RoleService(MongoDbContext db) : IRoleService
{
    public async Task<ApiResponse<List<RoleDto>>> GetAllAsync(PagedRequest req)
    {
        var filter = Builders<Role>.Filter.Eq(r => r.IsDeleted, false);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<Role>.Filter.Regex(r => r.Name, new BsonRegularExpression(req.Q, "i"));

        var total = (int)await db.Roles.CountDocumentsAsync(filter);
        var roles = await db.Roles.Find(filter)
            .SortBy(r => r.Name)
            .Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize)
            .ToListAsync();

        var dtos = await Task.WhenAll(roles.Select(r => BuildRoleDtoAsync(r)));
        return ApiResponse<List<RoleDto>>.OkPaged(dtos.ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<RoleDetailDto>> GetByIdAsync(int id)
    {
        var role = await db.Roles.Find(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Role not found.");

        var roleDepts = await db.RoleDepartments.Find(rd => rd.RoleId == id).ToListAsync();
        var deptIds   = roleDepts.Select(rd => rd.DepartmentId).ToList();
        var depts     = deptIds.Count > 0
            ? await db.Departments.Find(d => deptIds.Contains(d.Id) && !d.IsDeleted).ToListAsync()
            : new();

        var roleLocs = await db.RoleLocations.Find(rl => rl.RoleId == id).ToListAsync();
        var locIds   = roleLocs.Select(rl => rl.LocationId).ToList();
        var locs     = locIds.Count > 0
            ? await db.Locations.Find(l => locIds.Contains(l.Id) && !l.IsDeleted).ToListAsync()
            : new();

        var rolePerms = await db.RolePermissions.Find(rp => rp.RoleId == id).ToListAsync();
        var permIds   = rolePerms.Select(rp => rp.PermissionId).ToList();
        var perms     = permIds.Count > 0
            ? await db.Permissions.Find(p => permIds.Contains(p.Id)).ToListAsync()
            : new();

        return ApiResponse<RoleDetailDto>.Ok(new RoleDetailDto
        {
            Id          = role.Id,
            Name        = role.Name,
            CreatedAt   = role.CreatedAt,
            Departments = depts.Select(d => d.Name).ToList(),
            Locations   = locs.Select(l => l.Name).ToList(),
            Permissions = perms.Select(p => new PermissionDto { Id = p.Id, Name = p.Name, Module = p.Module }).ToList()
        });
    }

    public async Task<ApiResponse<List<RoleDto>>> GetDropdownAsync()
    {
        var items = await db.Roles.Find(r => !r.IsDeleted).SortBy(r => r.Name).ToListAsync();
        return ApiResponse<List<RoleDto>>.Ok(items.Select(r => new RoleDto { Id = r.Id, Name = r.Name }).ToList());
    }

    public async Task<ApiResponse<RoleDto>> CreateAsync(CreateRoleRequest req)
    {
        var role = new Role { Id = await db.GetNextIdAsync("roles"), Name = req.Name, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        await db.Roles.InsertOneAsync(role);
        await SyncDepartmentsAsync(role.Id, req.DepartmentIds);
        await SyncLocationsAsync(role.Id, req.LocationIds);
        var dto = await BuildRoleDtoAsync(role);
        return ApiResponse<RoleDto>.Ok(dto, "Role created.");
    }

    public async Task<ApiResponse<RoleDto>> UpdateAsync(int id, UpdateRoleRequest req)
    {
        var role = await db.Roles.Find(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Role not found.");
        var update = Builders<Role>.Update.Set(r => r.Name, req.Name).Set(r => r.UpdatedAt, DateTime.UtcNow);
        await db.Roles.UpdateOneAsync(r => r.Id == id, update);
        role.Name = req.Name;
        await SyncDepartmentsAsync(id, req.DepartmentIds);
        await SyncLocationsAsync(id, req.LocationIds);
        var dto = await BuildRoleDtoAsync(role);
        return ApiResponse<RoleDto>.Ok(dto, "Role updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Roles.Find(r => r.Id == id && !r.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Role not found.");
        var update = Builders<Role>.Update.Set(r => r.IsDeleted, true).Set(r => r.UpdatedAt, DateTime.UtcNow);
        await db.Roles.UpdateOneAsync(r => r.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Role deleted.");
    }

    public async Task<ApiResponse<List<PermissionDto>>> GetPermissionsAsync(int roleId)
    {
        var rolePerms = await db.RolePermissions.Find(rp => rp.RoleId == roleId).ToListAsync();
        var permIds   = rolePerms.Select(rp => rp.PermissionId).ToList();
        var perms     = permIds.Count > 0
            ? await db.Permissions.Find(p => permIds.Contains(p.Id)).ToListAsync()
            : new();
        return ApiResponse<List<PermissionDto>>.Ok(
            perms.Select(p => new PermissionDto { Id = p.Id, Name = p.Name, Module = p.Module }).ToList());
    }

    public async Task<ApiResponse<bool>> SetPermissionsAsync(int roleId, SetRolePermissionsRequest req)
    {
        await db.RolePermissions.DeleteManyAsync(rp => rp.RoleId == roleId);
        if (req.PermissionIds.Count > 0)
        {
            var newPerms = req.PermissionIds.Select(pid => new RolePermission
            {
                RoleId = roleId, PermissionId = pid
            }).ToList();
            await db.RolePermissions.InsertManyAsync(newPerms);
        }
        return ApiResponse<bool>.Ok(true, "Permissions updated.");
    }

    private async Task SyncDepartmentsAsync(int roleId, List<int> departmentIds)
    {
        await db.RoleDepartments.DeleteManyAsync(rd => rd.RoleId == roleId);
        if (departmentIds.Count > 0)
            await db.RoleDepartments.InsertManyAsync(departmentIds.Select(did =>
                new RoleDepartment { RoleId = roleId, DepartmentId = did }));
    }

    private async Task SyncLocationsAsync(int roleId, List<int> locationIds)
    {
        await db.RoleLocations.DeleteManyAsync(rl => rl.RoleId == roleId);
        if (locationIds.Count > 0)
            await db.RoleLocations.InsertManyAsync(locationIds.Select(lid =>
                new RoleLocation { RoleId = roleId, LocationId = lid }));
    }

    private async Task<RoleDto> BuildRoleDtoAsync(Role role)
    {
        var roleDepts = await db.RoleDepartments.Find(rd => rd.RoleId == role.Id).ToListAsync();
        var deptIds   = roleDepts.Select(rd => rd.DepartmentId).ToList();
        var depts     = deptIds.Count > 0
            ? await db.Departments.Find(d => deptIds.Contains(d.Id) && !d.IsDeleted).ToListAsync()
            : new();

        var roleLocs = await db.RoleLocations.Find(rl => rl.RoleId == role.Id).ToListAsync();
        var locIds   = roleLocs.Select(rl => rl.LocationId).ToList();
        var locs     = locIds.Count > 0
            ? await db.Locations.Find(l => locIds.Contains(l.Id) && !l.IsDeleted).ToListAsync()
            : new();

        return new RoleDto
        {
            Id          = role.Id,
            Name        = role.Name,
            CreatedAt   = role.CreatedAt,
            Departments = depts.Select(d => d.Name).ToList(),
            Locations   = locs.Select(l => l.Name).ToList()
        };
    }
}
