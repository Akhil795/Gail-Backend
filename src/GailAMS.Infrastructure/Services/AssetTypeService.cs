using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class AssetTypeService(MongoDbContext db, FileStorageService files) : IAssetTypeService
{
    private static AssetTypeDto ToDto(AssetType a, Location? loc = null) => new()
    {
        Id = a.Id, ImagePath = a.ImagePath, Name = a.Name, OtherInfo = a.OtherInfo, Make = a.Make, Model = a.Model,
        Specification = a.Specification, WarrantyAmcStatus = a.WarrantyAmcStatus,
        WarrantyAmcStartDate = a.WarrantyAmcStartDate, WarrantyAmcEndDate = a.WarrantyAmcEndDate,
        VendorName = a.VendorName, VendorAddress = a.VendorAddress, VendorContractNo = a.VendorContractNo,
        VendorEmail = a.VendorEmail, VendorContactNo = a.VendorContactNo, Purchased = a.Purchased,
        UnitPurchasedValue = a.UnitPurchasedValue, ProductiveLife = a.ProductiveLife,
        DocumentPath = a.DocumentPath, DocumentRemarks = a.DocumentRemarks, Remarks = a.Remarks,
        LocationId = a.LocationId, LocationName = loc?.Name, CreatedAt = a.CreatedAt
    };

    public async Task<ApiResponse<List<AssetTypeDto>>> GetAllAsync(PagedRequest req)
    {
        var filter = Builders<AssetType>.Filter.Eq(a => a.IsDeleted, false);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<AssetType>.Filter.Or(
                Builders<AssetType>.Filter.Regex(a => a.Name, new BsonRegularExpression(req.Q, "i")),
                Builders<AssetType>.Filter.Regex(a => a.Make, new BsonRegularExpression(req.Q, "i")),
                Builders<AssetType>.Filter.Regex(a => a.Model, new BsonRegularExpression(req.Q, "i")));

        var total = (int)await db.AssetTypes.CountDocumentsAsync(filter);
        var items = await db.AssetTypes.Find(filter)
            .SortBy(a => a.Name).ThenBy(a => a.Make)
            .Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        var locIds = items.Where(a => a.LocationId.HasValue).Select(a => a.LocationId!.Value).Distinct().ToList();
        var locs   = locIds.Count > 0 ? (await db.Locations.Find(l => locIds.Contains(l.Id)).ToListAsync()).ToDictionary(l => l.Id) : new();
        var dtos   = items.Select(a => ToDto(a, a.LocationId.HasValue && locs.TryGetValue(a.LocationId.Value, out var l) ? l : null)).ToList();
        return ApiResponse<List<AssetTypeDto>>.OkPaged(dtos, req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<AssetTypeDto>> GetByIdAsync(int id)
    {
        var at = await db.AssetTypes.Find(a => a.Id == id && !a.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Asset type not found.");
        var loc = at.LocationId.HasValue ? await db.Locations.Find(l => l.Id == at.LocationId.Value).FirstOrDefaultAsync() : null;
        return ApiResponse<AssetTypeDto>.Ok(ToDto(at, loc));
    }

    public async Task<ApiResponse<List<AssetTypeDto>>> GetDropdownAsync()
    {
        var items = await db.AssetTypes.Find(a => !a.IsDeleted).SortBy(a => a.Name).ToListAsync();
        return ApiResponse<List<AssetTypeDto>>.Ok(items.Select(a => ToDto(a)).ToList());
    }

    public async Task<ApiResponse<List<string>>> GetDistinctNamesAsync()
    {
        var names = await db.AssetTypes.Distinct<string>("Name", Builders<AssetType>.Filter.Eq(a => a.IsDeleted, false)).ToListAsync();
        return ApiResponse<List<string>>.Ok(names.OrderBy(n => n).ToList());
    }

    public async Task<ApiResponse<List<string>>> GetDistinctMakesAsync(string typeName)
    {
        var filter = Builders<AssetType>.Filter.And(Builders<AssetType>.Filter.Eq(a => a.Name, typeName), Builders<AssetType>.Filter.Eq(a => a.IsDeleted, false));
        var makes = await db.AssetTypes.Distinct<string>("Make", filter).ToListAsync();
        return ApiResponse<List<string>>.Ok(makes.OrderBy(m => m).ToList());
    }

    public async Task<ApiResponse<List<string>>> GetDistinctModelsAsync(string typeName, string make)
    {
        var filter = Builders<AssetType>.Filter.And(
            Builders<AssetType>.Filter.Eq(a => a.Name, typeName), Builders<AssetType>.Filter.Eq(a => a.Make, make),
            Builders<AssetType>.Filter.Eq(a => a.IsDeleted, false));
        var models = await db.AssetTypes.Distinct<string>("Model", filter).ToListAsync();
        return ApiResponse<List<string>>.Ok(models.OrderBy(m => m).ToList());
    }

    public async Task<ApiResponse<AssetTypeDto>> CreateAsync(CreateAssetTypeRequest req, IFormFile? image, IFormFile? document)
    {
        var at = new AssetType
        {
            Id = await db.GetNextIdAsync("assetTypes"),
            Name = req.Name, OtherInfo = req.OtherInfo, Make = req.Make, Model = req.Model,
            Specification = req.Specification, WarrantyAmcStatus = req.WarrantyAmcStatus,
            WarrantyAmcStartDate = req.WarrantyAmcStartDate, WarrantyAmcEndDate = req.WarrantyAmcEndDate,
            VendorName = req.VendorName, VendorAddress = req.VendorAddress, VendorContractNo = req.VendorContractNo,
            VendorEmail = req.VendorEmail, VendorContactNo = req.VendorContactNo, Purchased = req.Purchased,
            UnitPurchasedValue = req.UnitPurchasedValue, ProductiveLife = req.ProductiveLife,
            DocumentRemarks = req.DocumentRemarks, Remarks = req.Remarks, LocationId = req.LocationId,
            ImagePath    = await files.SaveAsync(image, "asset-types/images"),
            DocumentPath = await files.SaveAsync(document, "asset-types/documents"),
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.AssetTypes.InsertOneAsync(at);
        return ApiResponse<AssetTypeDto>.Ok(ToDto(at), "Asset type created.");
    }

    public async Task<ApiResponse<AssetTypeDto>> UpdateAsync(int id, UpdateAssetTypeRequest req, IFormFile? image, IFormFile? document)
    {
        var at = await db.AssetTypes.Find(a => a.Id == id && !a.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Asset type not found.");

        var newImagePath = image != null ? await files.SaveAsync(image, "asset-types/images") : at.ImagePath;
        var newDocPath   = document != null ? await files.SaveAsync(document, "asset-types/documents") : at.DocumentPath;
        if (image != null) files.Delete(at.ImagePath);
        if (document != null) files.Delete(at.DocumentPath);

        var update = Builders<AssetType>.Update
            .Set(a => a.Name, req.Name).Set(a => a.OtherInfo, req.OtherInfo).Set(a => a.Make, req.Make).Set(a => a.Model, req.Model)
            .Set(a => a.Specification, req.Specification).Set(a => a.WarrantyAmcStatus, req.WarrantyAmcStatus)
            .Set(a => a.WarrantyAmcStartDate, req.WarrantyAmcStartDate).Set(a => a.WarrantyAmcEndDate, req.WarrantyAmcEndDate)
            .Set(a => a.VendorName, req.VendorName).Set(a => a.VendorAddress, req.VendorAddress).Set(a => a.VendorContractNo, req.VendorContractNo)
            .Set(a => a.VendorEmail, req.VendorEmail).Set(a => a.VendorContactNo, req.VendorContactNo).Set(a => a.Purchased, req.Purchased)
            .Set(a => a.UnitPurchasedValue, req.UnitPurchasedValue).Set(a => a.ProductiveLife, req.ProductiveLife)
            .Set(a => a.DocumentRemarks, req.DocumentRemarks).Set(a => a.Remarks, req.Remarks).Set(a => a.LocationId, req.LocationId)
            .Set(a => a.ImagePath, newImagePath).Set(a => a.DocumentPath, newDocPath).Set(a => a.UpdatedAt, DateTime.UtcNow);
        await db.AssetTypes.UpdateOneAsync(a => a.Id == id, update);
        at.Name = req.Name; at.LocationId = req.LocationId; at.ImagePath = newImagePath; at.DocumentPath = newDocPath;
        var loc = at.LocationId.HasValue ? await db.Locations.Find(l => l.Id == at.LocationId.Value).FirstOrDefaultAsync() : null;
        return ApiResponse<AssetTypeDto>.Ok(ToDto(at, loc), "Asset type updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.AssetTypes.Find(a => a.Id == id && !a.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Asset type not found.");
        var update = Builders<AssetType>.Update.Set(a => a.IsDeleted, true).Set(a => a.UpdatedAt, DateTime.UtcNow);
        await db.AssetTypes.UpdateOneAsync(a => a.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Asset type deleted.");
    }
}
