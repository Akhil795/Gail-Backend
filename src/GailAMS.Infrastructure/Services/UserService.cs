using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class UserService(MongoDbContext db) : IUserService
{
    public async Task<ApiResponse<List<UserDto>>> GetAllAsync(PagedRequest req)
    {
        var filter = Builders<User>.Filter.Eq(u => u.IsDeleted, false);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<User>.Filter.Or(
                Builders<User>.Filter.Regex(u => u.Name, new BsonRegularExpression(req.Q, "i")),
                Builders<User>.Filter.Regex(u => u.Username, new BsonRegularExpression(req.Q, "i")));

        var total = (int)await db.Users.CountDocumentsAsync(filter);
        var users = await db.Users.Find(filter)
            .SortBy(u => u.Name)
            .Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize)
            .ToListAsync();

        var dtos = await Task.WhenAll(users.Select(BuildUserDtoAsync));
        return ApiResponse<List<UserDto>>.OkPaged(dtos.ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
    {
        var user = await db.Users.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("User not found.");
        return ApiResponse<UserDto>.Ok(await BuildUserDtoAsync(user));
    }

    public async Task<ApiResponse<UserDto>> CreateAsync(CreateUserRequest req)
    {
        var dup = await db.Users.Find(u => u.Username == req.Username && !u.IsDeleted).AnyAsync();
        if (dup) throw new InvalidOperationException("Username already exists.");

        var user = new User
        {
            Id           = await db.GetNextIdAsync("users"),
            Name         = req.Name, Username = req.Username, Email = req.Email, Mobile = req.Mobile,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            RoleId       = req.RoleId, IsActive = true,
            CreatedAt    = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.Users.InsertOneAsync(user);
        return ApiResponse<UserDto>.Ok(await BuildUserDtoAsync(user), "User created.");
    }

    public async Task<ApiResponse<UserDto>> UpdateAsync(int id, UpdateUserRequest req)
    {
        var user = await db.Users.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("User not found.");
        var update = Builders<User>.Update
            .Set(u => u.Name, req.Name).Set(u => u.Email, req.Email).Set(u => u.Mobile, req.Mobile)
            .Set(u => u.RoleId, req.RoleId).Set(u => u.UpdatedAt, DateTime.UtcNow);
        await db.Users.UpdateOneAsync(u => u.Id == id, update);
        user.Name = req.Name; user.Email = req.Email; user.Mobile = req.Mobile; user.RoleId = req.RoleId;
        return ApiResponse<UserDto>.Ok(await BuildUserDtoAsync(user), "User updated.");
    }

    public async Task<ApiResponse<bool>> ToggleStatusAsync(int id)
    {
        var user = await db.Users.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("User not found.");
        var update = Builders<User>.Update.Set(u => u.IsActive, !user.IsActive).Set(u => u.UpdatedAt, DateTime.UtcNow);
        await db.Users.UpdateOneAsync(u => u.Id == id, update);
        return ApiResponse<bool>.Ok(!user.IsActive, user.IsActive ? "User disabled." : "User enabled.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Users.Find(u => u.Id == id && !u.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("User not found.");
        var update = Builders<User>.Update.Set(u => u.IsDeleted, true).Set(u => u.UpdatedAt, DateTime.UtcNow);
        await db.Users.UpdateOneAsync(u => u.Id == id, update);
        return ApiResponse<bool>.Ok(true, "User deleted.");
    }

    public async Task<ApiResponse<string>> GetPasswordAsync(int id)
    {
        var user = await db.Users.Find(u => u.Id == id && !u.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("User not found.");
        return ApiResponse<string>.Ok(user.PasswordHash);
    }

    private async Task<UserDto> BuildUserDtoAsync(User u)
    {
        var role = u.RoleId.HasValue
            ? await db.Roles.Find(r => r.Id == u.RoleId.Value && !r.IsDeleted).FirstOrDefaultAsync()
            : null;

        var deptNames = new List<string>();
        var locNames  = new List<string>();
        if (role != null)
        {
            var roleDepts = await db.RoleDepartments.Find(rd => rd.RoleId == role.Id).ToListAsync();
            var deptIds   = roleDepts.Select(rd => rd.DepartmentId).ToList();
            if (deptIds.Count > 0)
            {
                var depts = await db.Departments.Find(d => deptIds.Contains(d.Id) && !d.IsDeleted).ToListAsync();
                deptNames = depts.Select(d => d.Name).ToList();
            }
            var roleLocs = await db.RoleLocations.Find(rl => rl.RoleId == role.Id).ToListAsync();
            var locIds   = roleLocs.Select(rl => rl.LocationId).ToList();
            if (locIds.Count > 0)
            {
                var locs = await db.Locations.Find(l => locIds.Contains(l.Id) && !l.IsDeleted).ToListAsync();
                locNames = locs.Select(l => l.Name).ToList();
            }
        }

        return new UserDto
        {
            Id          = u.Id, Name = u.Name, Username = u.Username, Email = u.Email, Mobile = u.Mobile,
            RoleId      = u.RoleId, Role = role?.Name, IsActive = u.IsActive, CreatedAt = u.CreatedAt,
            Departments = deptNames, Locations = locNames
        };
    }
}
