using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Location;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class SubLocationService(MongoDbContext db) : ISubLocationService
{
    private static SubLocationDto ToDto(SubLocation s, string? locationName = null) => new()
    {
        Id = s.Id, LocationId = s.LocationId, LocationName = locationName ?? string.Empty,
        Name = s.Name, Remarks = s.Remarks, CreatedAt = s.CreatedAt
    };

    public async Task<ApiResponse<List<SubLocationDto>>> GetAllAsync(PagedRequest req, int? locationId)
    {
        var filter = Builders<SubLocation>.Filter.Eq(s => s.IsDeleted, false);
        if (locationId.HasValue) filter &= Builders<SubLocation>.Filter.Eq(s => s.LocationId, locationId.Value);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<SubLocation>.Filter.Regex(s => s.Name, new BsonRegularExpression(req.Q, "i"));

        var total = (int)await db.SubLocations.CountDocumentsAsync(filter);
        var items = await db.SubLocations.Find(filter)
            .SortBy(s => s.Name).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        var locIds = items.Select(s => s.LocationId).Distinct().ToList();
        var locs   = locIds.Count > 0
            ? (await db.Locations.Find(l => locIds.Contains(l.Id)).ToListAsync()).ToDictionary(l => l.Id)
            : new Dictionary<int, Location>();

        var dtos = items.Select(s => ToDto(s, locs.TryGetValue(s.LocationId, out var l) ? l.Name : null)).ToList();
        return ApiResponse<List<SubLocationDto>>.OkPaged(dtos, req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<List<SubLocationDto>>> GetDropdownAsync(int? locationId)
    {
        var filter = Builders<SubLocation>.Filter.Eq(s => s.IsDeleted, false);
        if (locationId.HasValue) filter &= Builders<SubLocation>.Filter.Eq(s => s.LocationId, locationId.Value);
        var items = await db.SubLocations.Find(filter).SortBy(s => s.Name).ToListAsync();
        return ApiResponse<List<SubLocationDto>>.Ok(items.Select(s => ToDto(s)).ToList());
    }

    public async Task<ApiResponse<SubLocationDto>> CreateAsync(CreateSubLocationRequest req)
    {
        var sub = new SubLocation
        {
            Id = await db.GetNextIdAsync("subLocations"),
            LocationId = req.LocationId, Name = req.Name, Remarks = req.Remarks,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.SubLocations.InsertOneAsync(sub);
        var loc = await db.Locations.Find(l => l.Id == req.LocationId).FirstOrDefaultAsync();
        return ApiResponse<SubLocationDto>.Ok(ToDto(sub, loc?.Name), "Sub location created.");
    }

    public async Task<ApiResponse<SubLocationDto>> UpdateAsync(int id, UpdateSubLocationRequest req)
    {
        var sub = await db.SubLocations.Find(s => s.Id == id && !s.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Sub location not found.");
        var update = Builders<SubLocation>.Update
            .Set(s => s.LocationId, req.LocationId).Set(s => s.Name, req.Name)
            .Set(s => s.Remarks, req.Remarks).Set(s => s.UpdatedAt, DateTime.UtcNow);
        await db.SubLocations.UpdateOneAsync(s => s.Id == id, update);
        sub.LocationId = req.LocationId; sub.Name = req.Name; sub.Remarks = req.Remarks;
        var loc = await db.Locations.Find(l => l.Id == req.LocationId).FirstOrDefaultAsync();
        return ApiResponse<SubLocationDto>.Ok(ToDto(sub, loc?.Name), "Sub location updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.SubLocations.Find(s => s.Id == id && !s.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Sub location not found.");
        var update = Builders<SubLocation>.Update.Set(s => s.IsDeleted, true).Set(s => s.UpdatedAt, DateTime.UtcNow);
        await db.SubLocations.UpdateOneAsync(s => s.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Sub location deleted.");
    }
}
