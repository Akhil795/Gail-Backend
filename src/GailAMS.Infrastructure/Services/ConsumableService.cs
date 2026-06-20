using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Consumable;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class ConsumableService(MongoDbContext db) : IConsumableService
{
    private static ConsumableDto ToDto(Consumable c, AssetType? at = null, Store? store = null) => new()
    {
        Id = c.Id, AssetTypeId = c.AssetTypeId,
        AssetTypeName = at?.Name, AssetMake = at?.Make, AssetModel = at?.Model,
        StoreId = c.StoreId, StoreName = store?.Name ?? string.Empty,
        ConsumableType = c.ConsumableType, ConsumableMake = c.ConsumableMake, ConsumableModel = c.ConsumableModel,
        ContractNo = c.ContractNo, WarrantyStatus = c.WarrantyStatus,
        WarrantyStartDate = c.WarrantyStartDate, WarrantyEndDate = c.WarrantyEndDate,
        VendorName = c.VendorName, VendorContactNo = c.VendorContactNo,
        ContractQty = c.ContractQty, StockQty = c.StockQty, LowStockThreshold = c.LowStockThreshold,
        IsLowStock = c.StockQty <= c.LowStockThreshold, CreatedAt = c.CreatedAt
    };

    public async Task<ApiResponse<List<ConsumableDto>>> GetAllAsync(PagedRequest req, int? assetTypeId, int? storeId)
    {
        var filter = Builders<Consumable>.Filter.Eq(c => c.IsDeleted, false);
        if (assetTypeId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.AssetTypeId, assetTypeId.Value);
        if (storeId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.StoreId, storeId.Value);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<Consumable>.Filter.Or(
                Builders<Consumable>.Filter.Regex(c => c.ConsumableType, new BsonRegularExpression(req.Q, "i")),
                Builders<Consumable>.Filter.Regex(c => c.ConsumableMake, new BsonRegularExpression(req.Q, "i")),
                Builders<Consumable>.Filter.Regex(c => c.ConsumableModel, new BsonRegularExpression(req.Q, "i")));

        var total = (int)await db.Consumables.CountDocumentsAsync(filter);
        var items = await db.Consumables.Find(filter).SortBy(c => c.ConsumableType)
            .Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();
        var dtos = await BuildConsumableDtosAsync(items);
        return ApiResponse<List<ConsumableDto>>.OkPaged(dtos, req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<ConsumableDto>> GetByIdAsync(int id)
    {
        var c = await db.Consumables.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Consumable not found.");
        var dtos = await BuildConsumableDtosAsync(new[] { c });
        return ApiResponse<ConsumableDto>.Ok(dtos[0]);
    }

    public async Task<ApiResponse<List<string>>> GetDistinctTypesAsync(int? assetTypeId)
    {
        var filter = Builders<Consumable>.Filter.Eq(c => c.IsDeleted, false);
        if (assetTypeId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.AssetTypeId, assetTypeId.Value);
        var types = await db.Consumables.Distinct<string>("ConsumableType", filter).ToListAsync();
        return ApiResponse<List<string>>.Ok(types.OrderBy(t => t).ToList());
    }

    public async Task<ApiResponse<List<string>>> GetDistinctMakesAsync(int? assetTypeId, string? type)
    {
        var filter = Builders<Consumable>.Filter.Eq(c => c.IsDeleted, false);
        if (assetTypeId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.AssetTypeId, assetTypeId.Value);
        if (!string.IsNullOrWhiteSpace(type)) filter &= Builders<Consumable>.Filter.Eq(c => c.ConsumableType, type);
        var makes = await db.Consumables.Distinct<string>("ConsumableMake", filter).ToListAsync();
        return ApiResponse<List<string>>.Ok(makes.OrderBy(m => m).ToList());
    }

    public async Task<ApiResponse<List<string>>> GetDistinctModelsAsync(int? assetTypeId, string? type, string? make)
    {
        var filter = Builders<Consumable>.Filter.Eq(c => c.IsDeleted, false);
        if (assetTypeId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.AssetTypeId, assetTypeId.Value);
        if (!string.IsNullOrWhiteSpace(type)) filter &= Builders<Consumable>.Filter.Eq(c => c.ConsumableType, type);
        if (!string.IsNullOrWhiteSpace(make)) filter &= Builders<Consumable>.Filter.Eq(c => c.ConsumableMake, make);
        var models = await db.Consumables.Distinct<string>("ConsumableModel", filter).ToListAsync();
        return ApiResponse<List<string>>.Ok(models.OrderBy(m => m).ToList());
    }

    public async Task<ApiResponse<int>> GetStockInfoAsync(int consumableId)
    {
        var c = await db.Consumables.Find(x => x.Id == consumableId && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Consumable not found.");
        return ApiResponse<int>.Ok(c.StockQty);
    }

    public async Task<ApiResponse<ConsumableDto>> CreateAsync(CreateConsumableRequest req)
    {
        var c = new Consumable
        {
            Id = await db.GetNextIdAsync("consumables"),
            AssetTypeId = req.AssetTypeId, StoreId = req.StoreId,
            ConsumableType = req.ConsumableType, ConsumableMake = req.ConsumableMake, ConsumableModel = req.ConsumableModel,
            ContractNo = req.ContractNo, WarrantyStatus = req.WarrantyStatus,
            WarrantyStartDate = req.WarrantyStartDate, WarrantyEndDate = req.WarrantyEndDate,
            VendorName = req.VendorName, VendorAddress = req.VendorAddress,
            VendorEmail = req.VendorEmail, VendorContactNo = req.VendorContactNo,
            ContractQty = req.ContractQty, StockQty = req.StockQty, LowStockThreshold = req.LowStockThreshold,
            Purchased = req.Purchased, Remarks = req.Remarks,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.Consumables.InsertOneAsync(c);
        var dtos = await BuildConsumableDtosAsync(new[] { c });
        return ApiResponse<ConsumableDto>.Ok(dtos[0], "Consumable created.");
    }

    public async Task<ApiResponse<ConsumableDto>> UpdateAsync(int id, UpdateConsumableRequest req)
    {
        var c = await db.Consumables.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Consumable not found.");
        var update = Builders<Consumable>.Update
            .Set(x => x.AssetTypeId, req.AssetTypeId).Set(x => x.StoreId, req.StoreId)
            .Set(x => x.ConsumableType, req.ConsumableType).Set(x => x.ConsumableMake, req.ConsumableMake).Set(x => x.ConsumableModel, req.ConsumableModel)
            .Set(x => x.ContractNo, req.ContractNo).Set(x => x.WarrantyStatus, req.WarrantyStatus)
            .Set(x => x.WarrantyStartDate, req.WarrantyStartDate).Set(x => x.WarrantyEndDate, req.WarrantyEndDate)
            .Set(x => x.VendorName, req.VendorName).Set(x => x.VendorAddress, req.VendorAddress)
            .Set(x => x.VendorEmail, req.VendorEmail).Set(x => x.VendorContactNo, req.VendorContactNo)
            .Set(x => x.ContractQty, req.ContractQty).Set(x => x.StockQty, req.StockQty)
            .Set(x => x.LowStockThreshold, req.LowStockThreshold).Set(x => x.Purchased, req.Purchased)
            .Set(x => x.Remarks, req.Remarks).Set(x => x.UpdatedAt, DateTime.UtcNow);
        await db.Consumables.UpdateOneAsync(x => x.Id == id, update);
        c.AssetTypeId = req.AssetTypeId; c.StoreId = req.StoreId; c.StockQty = req.StockQty;
        var dtos = await BuildConsumableDtosAsync(new[] { c });
        return ApiResponse<ConsumableDto>.Ok(dtos[0], "Consumable updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Consumables.Find(x => x.Id == id && !x.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Consumable not found.");
        var update = Builders<Consumable>.Update.Set(c => c.IsDeleted, true).Set(c => c.UpdatedAt, DateTime.UtcNow);
        await db.Consumables.UpdateOneAsync(c => c.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Consumable deleted.");
    }

    private async Task<List<ConsumableDto>> BuildConsumableDtosAsync(IEnumerable<Consumable> consumables)
    {
        var list     = consumables.ToList();
        var atIds    = list.Where(c => c.AssetTypeId.HasValue).Select(c => c.AssetTypeId!.Value).Distinct().ToList();
        var storeIds = list.Select(c => c.StoreId).Distinct().ToList();
        var ats      = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();
        var stores   = storeIds.Count > 0 ? (await db.Stores.Find(s => storeIds.Contains(s.Id)).ToListAsync()).ToDictionary(s => s.Id) : new();
        return list.Select(c => ToDto(c,
            c.AssetTypeId.HasValue && ats.TryGetValue(c.AssetTypeId.Value, out var at) ? at : null,
            stores.TryGetValue(c.StoreId, out var s) ? s : null)).ToList();
    }
}
