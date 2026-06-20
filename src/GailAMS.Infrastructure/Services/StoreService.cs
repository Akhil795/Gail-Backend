using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Location;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class StoreService(MongoDbContext db) : IStoreService
{
    private static StoreDto ToDto(Store s) => new() { Id = s.Id, State = s.State, Name = s.Name, Remarks = s.Remarks, CreatedAt = s.CreatedAt };

    public async Task<ApiResponse<List<StoreDto>>> GetAllAsync(PagedRequest req, string? state)
    {
        var filter = Builders<Store>.Filter.Eq(s => s.IsDeleted, false);
        if (!string.IsNullOrWhiteSpace(state)) filter &= Builders<Store>.Filter.Eq(s => s.State, state);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<Store>.Filter.Or(
                Builders<Store>.Filter.Regex(s => s.Name, new BsonRegularExpression(req.Q, "i")),
                Builders<Store>.Filter.Regex(s => s.State, new BsonRegularExpression(req.Q, "i")));

        var total = (int)await db.Stores.CountDocumentsAsync(filter);
        var items = await db.Stores.Find(filter)
            .SortBy(s => s.State).ThenBy(s => s.Name)
            .Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize)
            .ToListAsync();
        return ApiResponse<List<StoreDto>>.OkPaged(items.Select(ToDto).ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<List<StoreDto>>> GetDropdownAsync()
    {
        var items = await db.Stores.Find(s => !s.IsDeleted).SortBy(s => s.Name).ToListAsync();
        return ApiResponse<List<StoreDto>>.Ok(items.Select(ToDto).ToList());
    }

    public async Task<ApiResponse<StoreDto>> CreateAsync(CreateStoreRequest req)
    {
        var store = new Store
        {
            Id = await db.GetNextIdAsync("stores"),
            State = req.State, Name = req.Name, Remarks = req.Remarks,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.Stores.InsertOneAsync(store);
        return ApiResponse<StoreDto>.Ok(ToDto(store), "Store created.");
    }

    public async Task<ApiResponse<StoreDto>> UpdateAsync(int id, UpdateStoreRequest req)
    {
        var store = await db.Stores.Find(s => s.Id == id && !s.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Store not found.");
        var update = Builders<Store>.Update
            .Set(s => s.State, req.State).Set(s => s.Name, req.Name)
            .Set(s => s.Remarks, req.Remarks).Set(s => s.UpdatedAt, DateTime.UtcNow);
        await db.Stores.UpdateOneAsync(s => s.Id == id, update);
        store.State = req.State; store.Name = req.Name; store.Remarks = req.Remarks;
        return ApiResponse<StoreDto>.Ok(ToDto(store), "Store updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Stores.Find(s => s.Id == id && !s.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Store not found.");
        var update = Builders<Store>.Update.Set(s => s.IsDeleted, true).Set(s => s.UpdatedAt, DateTime.UtcNow);
        await db.Stores.UpdateOneAsync(s => s.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Store deleted.");
    }
}
