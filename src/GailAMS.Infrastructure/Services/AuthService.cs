using GailAMS.Application.DTOs.Auth;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class AuthService(MongoDbContext db, IJwtService jwt) : IAuthService
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await db.Users.Find(u => u.Username == request.Username && !u.IsDeleted).FirstOrDefaultAsync();

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is disabled.");

        var role = user.RoleId.HasValue
            ? await db.Roles.Find(r => r.Id == user.RoleId.Value && !r.IsDeleted).FirstOrDefaultAsync()
            : null;

        var permissions = await GetPermissionsForRole(user.RoleId);

        return new LoginResponse
        {
            Token       = jwt.GenerateToken(user, permissions),
            UserId      = user.Id,
            Name        = user.Name,
            Username    = user.Username,
            Role        = role?.Name,
            Permissions = permissions
        };
    }

    public async Task<LoginResponse> GetMeAsync(int userId)
    {
        var user = await db.Users.Find(u => u.Id == userId && !u.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("User not found.");

        var role = user.RoleId.HasValue
            ? await db.Roles.Find(r => r.Id == user.RoleId.Value && !r.IsDeleted).FirstOrDefaultAsync()
            : null;

        var permissions = await GetPermissionsForRole(user.RoleId);

        return new LoginResponse
        {
            Token       = jwt.GenerateToken(user, permissions),
            UserId      = user.Id,
            Name        = user.Name,
            Username    = user.Username,
            Role        = role?.Name,
            Permissions = permissions
        };
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordRequest request)
    {
        var user = await db.Users.Find(u => u.Id == userId && !u.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("User not found.");

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            throw new UnauthorizedAccessException("Current password is incorrect.");

        var update = Builders<User>.Update
            .Set(u => u.PasswordHash, BCrypt.Net.BCrypt.HashPassword(request.NewPassword))
            .Set(u => u.UpdatedAt, DateTime.UtcNow);
        await db.Users.UpdateOneAsync(u => u.Id == userId, update);
    }

    private async Task<List<string>> GetPermissionsForRole(int? roleId)
    {
        if (!roleId.HasValue) return new();
        var rolePerms = await db.RolePermissions.Find(rp => rp.RoleId == roleId.Value).ToListAsync();
        if (rolePerms.Count == 0) return new();
        var permIds = rolePerms.Select(rp => rp.PermissionId).ToList();
        var perms = await db.Permissions.Find(p => permIds.Contains(p.Id)).ToListAsync();
        return perms.Select(p => p.Name).ToList();
    }
}
