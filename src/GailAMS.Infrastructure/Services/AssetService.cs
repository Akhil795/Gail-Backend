using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class AssetService(MongoDbContext db, FileStorageService files) : IAssetService
{
    private static AssetDto ToDto(Asset a, AssetType? at = null, Store? store = null) => new()
    {
        Id = a.Id, AssetImagePath = a.AssetImagePath, SerialNoImagePath = a.SerialNoImagePath,
        AssetTypeId = a.AssetTypeId, AssetTypeName = at?.Name ?? string.Empty,
        Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
        StoreId = a.StoreId, StoreName = store?.Name ?? string.Empty,
        SerialNo = a.SerialNo, CompanyCode = a.CompanyCode, CapitalizedPlantCode = a.CapitalizedPlantCode,
        SapAssetId = a.SapAssetId, BarcodeId = a.BarcodeId, Acquisition = a.Acquisition,
        Remarks = a.Remarks, Status = a.Status, CreatedAt = a.CreatedAt
    };

    public async Task<ApiResponse<List<AssetDto>>> GetAllAsync(PagedRequest req, int? assetTypeId, int? storeId, string? status)
    {
        var filter = Builders<Asset>.Filter.Eq(a => a.IsDeleted, false);
        if (assetTypeId.HasValue) filter &= Builders<Asset>.Filter.Eq(a => a.AssetTypeId, assetTypeId.Value);
        if (storeId.HasValue) filter &= Builders<Asset>.Filter.Eq(a => a.StoreId, storeId.Value);
        if (!string.IsNullOrWhiteSpace(status)) filter &= Builders<Asset>.Filter.Eq(a => a.Status, status);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<Asset>.Filter.Or(
                Builders<Asset>.Filter.Regex(a => a.SerialNo, new BsonRegularExpression(req.Q, "i")),
                Builders<Asset>.Filter.Regex(a => a.SapAssetId, new BsonRegularExpression(req.Q, "i")),
                Builders<Asset>.Filter.Regex(a => a.BarcodeId, new BsonRegularExpression(req.Q, "i")));

        var total  = (int)await db.Assets.CountDocumentsAsync(filter);
        var assets = await db.Assets.Find(filter)
            .SortByDescending(a => a.CreatedAt).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        var dtos = await BuildAssetDtosAsync(assets);
        return ApiResponse<List<AssetDto>>.OkPaged(dtos, req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<AssetDto>> GetByIdAsync(int id)
    {
        var a = await db.Assets.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Asset not found.");
        var dtos = await BuildAssetDtosAsync(new[] { a });
        return ApiResponse<AssetDto>.Ok(dtos[0]);
    }

    public async Task<ApiResponse<List<AssetDto>>> GetAvailableAsync(int? assetTypeId, string? make, string? model)
    {
        var filter = Builders<Asset>.Filter.And(
            Builders<Asset>.Filter.Eq(a => a.IsDeleted, false),
            Builders<Asset>.Filter.Eq(a => a.Status, "Available"));
        if (assetTypeId.HasValue) filter &= Builders<Asset>.Filter.Eq(a => a.AssetTypeId, assetTypeId.Value);

        var assets = await db.Assets.Find(filter).SortBy(a => a.SerialNo).ToListAsync();

        if (!string.IsNullOrWhiteSpace(make) || !string.IsNullOrWhiteSpace(model))
        {
            var atIds    = assets.Select(a => a.AssetTypeId).Distinct().ToList();
            var atFilter = Builders<AssetType>.Filter.And(
                Builders<AssetType>.Filter.In(at => at.Id, atIds),
                Builders<AssetType>.Filter.Eq(at => at.IsDeleted, false));
            if (!string.IsNullOrWhiteSpace(make))  atFilter &= Builders<AssetType>.Filter.Eq(at => at.Make, make);
            if (!string.IsNullOrWhiteSpace(model)) atFilter &= Builders<AssetType>.Filter.Eq(at => at.Model, model);
            var matchingAts = (await db.AssetTypes.Find(atFilter).ToListAsync()).Select(at => at.Id).ToHashSet();
            assets = assets.Where(a => matchingAts.Contains(a.AssetTypeId)).ToList();
        }

        var dtos = await BuildAssetDtosAsync(assets);
        return ApiResponse<List<AssetDto>>.Ok(dtos);
    }

    public async Task<ApiResponse<AssetDto>> CreateAsync(CreateAssetRequest req, IFormFile? assetImage, IFormFile? serialNoImage)
    {
        var asset = new Asset
        {
            Id = await db.GetNextIdAsync("assets"),
            AssetTypeId = req.AssetTypeId, StoreId = req.StoreId, SerialNo = req.SerialNo,
            CompanyCode = req.CompanyCode, CapitalizedPlantCode = req.CapitalizedPlantCode,
            SapAssetId = req.SapAssetId, Acquisition = req.Acquisition, Remarks = req.Remarks,
            BarcodeId         = $"GAIL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}",
            AssetImagePath    = await files.SaveAsync(assetImage, "assets/images"),
            SerialNoImagePath = await files.SaveAsync(serialNoImage, "assets/serial-images"),
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.Assets.InsertOneAsync(asset);
        var dtos = await BuildAssetDtosAsync(new[] { asset });
        return ApiResponse<AssetDto>.Ok(dtos[0], "Asset created.");
    }

    public async Task<ApiResponse<AssetDto>> UpdateAsync(int id, UpdateAssetRequest req, IFormFile? assetImage, IFormFile? serialNoImage)
    {
        var asset = await db.Assets.Find(a => a.Id == id && !a.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Asset not found.");

        var newImg = assetImage != null ? await files.SaveAsync(assetImage, "assets/images") : asset.AssetImagePath;
        var newSn  = serialNoImage != null ? await files.SaveAsync(serialNoImage, "assets/serial-images") : asset.SerialNoImagePath;
        if (assetImage != null) files.Delete(asset.AssetImagePath);
        if (serialNoImage != null) files.Delete(asset.SerialNoImagePath);

        var update = Builders<Asset>.Update
            .Set(a => a.AssetTypeId, req.AssetTypeId).Set(a => a.StoreId, req.StoreId).Set(a => a.SerialNo, req.SerialNo)
            .Set(a => a.CompanyCode, req.CompanyCode).Set(a => a.CapitalizedPlantCode, req.CapitalizedPlantCode)
            .Set(a => a.SapAssetId, req.SapAssetId).Set(a => a.Acquisition, req.Acquisition).Set(a => a.Remarks, req.Remarks)
            .Set(a => a.AssetImagePath, newImg).Set(a => a.SerialNoImagePath, newSn).Set(a => a.UpdatedAt, DateTime.UtcNow);
        await db.Assets.UpdateOneAsync(a => a.Id == id, update);
        asset.AssetTypeId = req.AssetTypeId; asset.StoreId = req.StoreId; asset.AssetImagePath = newImg; asset.SerialNoImagePath = newSn;
        var dtos = await BuildAssetDtosAsync(new[] { asset });
        return ApiResponse<AssetDto>.Ok(dtos[0], "Asset updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Assets.Find(a => a.Id == id && !a.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Asset not found.");
        var update = Builders<Asset>.Update.Set(a => a.IsDeleted, true).Set(a => a.UpdatedAt, DateTime.UtcNow);
        await db.Assets.UpdateOneAsync(a => a.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Asset deleted.");
    }

    public async Task<ApiResponse<string>> GenerateBarcodeAsync(int id)
    {
        var exists = await db.Assets.Find(a => a.Id == id && !a.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Asset not found.");
        var barcode = $"GAIL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
        var update = Builders<Asset>.Update.Set(a => a.BarcodeId, barcode).Set(a => a.UpdatedAt, DateTime.UtcNow);
        await db.Assets.UpdateOneAsync(a => a.Id == id, update);
        return ApiResponse<string>.Ok(barcode, "Barcode generated.");
    }

    private async Task<List<AssetDto>> BuildAssetDtosAsync(IEnumerable<Asset> assets)
    {
        var list    = assets.ToList();
        var atIds   = list.Select(a => a.AssetTypeId).Distinct().ToList();
        var storeIds = list.Select(a => a.StoreId).Distinct().ToList();
        var ats     = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();
        var stores  = storeIds.Count > 0 ? (await db.Stores.Find(s => storeIds.Contains(s.Id)).ToListAsync()).ToDictionary(s => s.Id) : new();
        return list.Select(a => ToDto(a,
            ats.TryGetValue(a.AssetTypeId, out var at) ? at : null,
            stores.TryGetValue(a.StoreId, out var s) ? s : null)).ToList();
    }
}
