using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Location;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class LocationService(MongoDbContext db) : ILocationService
{
    private static LocationDto ToDto(Location l, Store? store = null) => new()
    {
        Id = l.Id, Name = l.Name, Address = l.Address, State = l.State, StoreId = l.StoreId,
        StoreName = store?.Name, GstNo = l.GstNo, PlantCode = l.PlantCode, GlCode = l.GlCode,
        ContactPerson = l.ContactPerson, Remarks = l.Remarks, CreatedAt = l.CreatedAt
    };

    public async Task<ApiResponse<List<LocationDto>>> GetAllAsync(PagedRequest req, string? state, int? storeId)
    {
        var filter = Builders<Location>.Filter.Eq(l => l.IsDeleted, false);
        if (!string.IsNullOrWhiteSpace(state)) filter &= Builders<Location>.Filter.Eq(l => l.State, state);
        if (storeId.HasValue) filter &= Builders<Location>.Filter.Eq(l => l.StoreId, storeId);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<Location>.Filter.Regex(l => l.Name, new BsonRegularExpression(req.Q, "i"));

        var total = (int)await db.Locations.CountDocumentsAsync(filter);
        var items = await db.Locations.Find(filter)
            .SortBy(l => l.Name).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        var storeIds = items.Where(l => l.StoreId.HasValue).Select(l => l.StoreId!.Value).Distinct().ToList();
        var stores   = storeIds.Count > 0
            ? (await db.Stores.Find(s => storeIds.Contains(s.Id)).ToListAsync()).ToDictionary(s => s.Id)
            : new Dictionary<int, Store>();

        var dtos = items.Select(l => ToDto(l, l.StoreId.HasValue && stores.TryGetValue(l.StoreId.Value, out var s) ? s : null)).ToList();
        return ApiResponse<List<LocationDto>>.OkPaged(dtos, req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<LocationDto>> GetByIdAsync(int id)
    {
        var loc = await db.Locations.Find(l => l.Id == id && !l.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Location not found.");
        var store = loc.StoreId.HasValue
            ? await db.Stores.Find(s => s.Id == loc.StoreId.Value).FirstOrDefaultAsync()
            : null;
        return ApiResponse<LocationDto>.Ok(ToDto(loc, store));
    }

    public async Task<ApiResponse<List<LocationDto>>> GetDropdownAsync()
    {
        var items = await db.Locations.Find(l => !l.IsDeleted).SortBy(l => l.Name).ToListAsync();
        return ApiResponse<List<LocationDto>>.Ok(items.Select(l => ToDto(l)).ToList());
    }

    public async Task<ApiResponse<LocationDto>> CreateAsync(CreateLocationRequest req)
    {
        var loc = new Location
        {
            Id = await db.GetNextIdAsync("locations"),
            Name = req.Name, Address = req.Address, State = req.State, StoreId = req.StoreId,
            GstNo = req.GstNo, PlantCode = req.PlantCode, GlCode = req.GlCode,
            ContactPerson = req.ContactPerson, Remarks = req.Remarks,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.Locations.InsertOneAsync(loc);
        return ApiResponse<LocationDto>.Ok(ToDto(loc), "Location created.");
    }

    public async Task<ApiResponse<LocationDto>> UpdateAsync(int id, UpdateLocationRequest req)
    {
        var loc = await db.Locations.Find(l => l.Id == id && !l.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Location not found.");
        var update = Builders<Location>.Update
            .Set(l => l.Name, req.Name).Set(l => l.Address, req.Address).Set(l => l.State, req.State)
            .Set(l => l.StoreId, req.StoreId).Set(l => l.GstNo, req.GstNo).Set(l => l.PlantCode, req.PlantCode)
            .Set(l => l.GlCode, req.GlCode).Set(l => l.ContactPerson, req.ContactPerson)
            .Set(l => l.Remarks, req.Remarks).Set(l => l.UpdatedAt, DateTime.UtcNow);
        await db.Locations.UpdateOneAsync(l => l.Id == id, update);
        loc.Name = req.Name; loc.StoreId = req.StoreId;
        return ApiResponse<LocationDto>.Ok(ToDto(loc), "Location updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Locations.Find(l => l.Id == id && !l.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Location not found.");
        var update = Builders<Location>.Update.Set(l => l.IsDeleted, true).Set(l => l.UpdatedAt, DateTime.UtcNow);
        await db.Locations.UpdateOneAsync(l => l.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Location deleted.");
    }
}
