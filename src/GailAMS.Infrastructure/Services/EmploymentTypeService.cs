using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Employee;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class EmploymentTypeService(MongoDbContext db) : IEmploymentTypeService
{
    private static EmploymentTypeDto ToDto(EmploymentType e) => new() { Id = e.Id, Name = e.Name, CreatedAt = e.CreatedAt };

    public async Task<ApiResponse<List<EmploymentTypeDto>>> GetAllAsync(PagedRequest req)
    {
        var filter = Builders<EmploymentType>.Filter.Eq(e => e.IsDeleted, false);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<EmploymentType>.Filter.Regex(e => e.Name, new BsonRegularExpression(req.Q, "i"));

        var total = (int)await db.EmploymentTypes.CountDocumentsAsync(filter);
        var items = await db.EmploymentTypes.Find(filter)
            .SortBy(e => e.Name).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();
        return ApiResponse<List<EmploymentTypeDto>>.OkPaged(items.Select(ToDto).ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<List<EmploymentTypeDto>>> GetDropdownAsync()
    {
        var items = await db.EmploymentTypes.Find(e => !e.IsDeleted).SortBy(e => e.Name).ToListAsync();
        return ApiResponse<List<EmploymentTypeDto>>.Ok(items.Select(ToDto).ToList());
    }

    public async Task<ApiResponse<EmploymentTypeDto>> CreateAsync(CreateEmploymentTypeRequest req)
    {
        var et = new EmploymentType
        {
            Id = await db.GetNextIdAsync("employmentTypes"),
            Name = req.Name, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.EmploymentTypes.InsertOneAsync(et);
        return ApiResponse<EmploymentTypeDto>.Ok(ToDto(et), "Employment type created.");
    }

    public async Task<ApiResponse<EmploymentTypeDto>> UpdateAsync(int id, UpdateEmploymentTypeRequest req)
    {
        var et = await db.EmploymentTypes.Find(e => e.Id == id && !e.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Employment type not found.");
        var update = Builders<EmploymentType>.Update.Set(e => e.Name, req.Name).Set(e => e.UpdatedAt, DateTime.UtcNow);
        await db.EmploymentTypes.UpdateOneAsync(e => e.Id == id, update);
        et.Name = req.Name;
        return ApiResponse<EmploymentTypeDto>.Ok(ToDto(et), "Employment type updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.EmploymentTypes.Find(e => e.Id == id && !e.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Employment type not found.");
        var update = Builders<EmploymentType>.Update.Set(e => e.IsDeleted, true).Set(e => e.UpdatedAt, DateTime.UtcNow);
        await db.EmploymentTypes.UpdateOneAsync(e => e.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Employment type deleted.");
    }
}
