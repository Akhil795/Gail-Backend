using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class DepartmentService(MongoDbContext db) : IDepartmentService
{
    private static DepartmentDto ToDto(Department d) => new() { Id = d.Id, Name = d.Name, CreatedAt = d.CreatedAt };

    public async Task<ApiResponse<List<DepartmentDto>>> GetAllAsync(PagedRequest req)
    {
        var filter = Builders<Department>.Filter.Eq(d => d.IsDeleted, false);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<Department>.Filter.Regex(d => d.Name, new BsonRegularExpression(req.Q, "i"));

        var total = (int)await db.Departments.CountDocumentsAsync(filter);
        var items = await db.Departments.Find(filter)
            .SortBy(d => d.Name)
            .Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize)
            .ToListAsync();

        return ApiResponse<List<DepartmentDto>>.OkPaged(items.Select(ToDto).ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<List<DepartmentDto>>> GetDropdownAsync()
    {
        var items = await db.Departments.Find(d => !d.IsDeleted).SortBy(d => d.Name).ToListAsync();
        return ApiResponse<List<DepartmentDto>>.Ok(items.Select(ToDto).ToList());
    }

    public async Task<ApiResponse<DepartmentDto>> CreateAsync(CreateDepartmentRequest req)
    {
        var dept = new Department
        {
            Id = await db.GetNextIdAsync("departments"),
            Name = req.Name, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.Departments.InsertOneAsync(dept);
        return ApiResponse<DepartmentDto>.Ok(ToDto(dept), "Department created.");
    }

    public async Task<ApiResponse<DepartmentDto>> UpdateAsync(int id, UpdateDepartmentRequest req)
    {
        var dept = await db.Departments.Find(d => d.Id == id && !d.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Department not found.");
        var update = Builders<Department>.Update.Set(d => d.Name, req.Name).Set(d => d.UpdatedAt, DateTime.UtcNow);
        await db.Departments.UpdateOneAsync(d => d.Id == id, update);
        dept.Name = req.Name;
        return ApiResponse<DepartmentDto>.Ok(ToDto(dept), "Department updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Departments.Find(d => d.Id == id && !d.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Department not found.");
        var update = Builders<Department>.Update.Set(d => d.IsDeleted, true).Set(d => d.UpdatedAt, DateTime.UtcNow);
        await db.Departments.UpdateOneAsync(d => d.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Department deleted.");
    }
}
