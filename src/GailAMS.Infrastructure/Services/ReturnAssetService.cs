using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class ReturnAssetService(MongoDbContext db, FileStorageService files) : IReturnAssetService
{
    public async Task<ApiResponse<List<ReturnAssetDto>>> GetAllAsync(PagedRequest req, int? employmentTypeId, int? employeeId)
    {
        var filter = Builders<ReturnAsset>.Filter.Empty;
        if (employmentTypeId.HasValue) filter &= Builders<ReturnAsset>.Filter.Eq(ra => ra.EmploymentTypeId, employmentTypeId.Value);
        if (employeeId.HasValue) filter &= Builders<ReturnAsset>.Filter.Eq(ra => ra.EmployeeId, employeeId.Value);

        var total = (int)await db.ReturnAssets.CountDocumentsAsync(filter);
        var items = await db.ReturnAssets.Find(filter)
            .SortByDescending(ra => ra.ReturnedOn).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        var dtos = await Task.WhenAll(items.Select(BuildReturnDtoAsync));
        return ApiResponse<List<ReturnAssetDto>>.OkPaged(dtos.ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<ReturnAssetDto>> GetByIdAsync(int id)
    {
        var ra = await db.ReturnAssets.Find(x => x.Id == id).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Return record not found.");
        return ApiResponse<ReturnAssetDto>.Ok(await BuildReturnDtoAsync(ra));
    }

    public async Task<ApiResponse<ReturnAssetDto>> CreateAsync(CreateReturnAssetRequest req)
    {
        using var session = await db.Client.StartSessionAsync();
        session.StartTransaction();
        try
        {
            var ret = new ReturnAsset
            {
                Id = await db.GetNextIdAsync("returnAssets"),
                ReturnedOn = DateTime.UtcNow, EmploymentTypeId = req.EmploymentTypeId,
                EmployeeId = req.EmployeeId, HodEmployeeId = req.HodEmployeeId,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
            };
            await db.ReturnAssets.InsertOneAsync(session, ret);

            foreach (var item in req.Items)
            {
                await db.ReturnAssetItems.InsertOneAsync(session, new ReturnAssetItem
                {
                    Id = await db.GetNextIdAsync("returnAssetItems"),
                    ReturnAssetId = ret.Id, AssetId = item.AssetId,
                    IssueAssetItemId = item.IssueAssetItemId, Remarks = item.Remarks
                });

                var itemUpd = Builders<IssueAssetItem>.Update.Set(i => i.IsReturned, true);
                await db.IssueAssetItems.UpdateOneAsync(session, i => i.Id == item.IssueAssetItemId, itemUpd);

                var assetUpd = Builders<Asset>.Update.Set(a => a.Status, "Available").Set(a => a.UpdatedAt, DateTime.UtcNow);
                await db.Assets.UpdateOneAsync(session, a => a.Id == item.AssetId, assetUpd);
            }

            await session.CommitTransactionAsync();
            return ApiResponse<ReturnAssetDto>.Ok(await BuildReturnDtoAsync(ret), "Assets returned successfully.");
        }
        catch
        {
            await session.AbortTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<ReturnAssetDto>> GetPrintReceiptAsync(int id)
    {
        var ra = await db.ReturnAssets.Find(x => x.Id == id).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Return record not found.");
        return ApiResponse<ReturnAssetDto>.Ok(await BuildReturnDtoAsync(ra));
    }

    public async Task<ApiResponse<bool>> UploadReceiptAsync(int id, IFormFile file)
    {
        var ra = await db.ReturnAssets.Find(x => x.Id == id).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Return record not found.");
        files.Delete(ra.ReturnReceiptFilePath);
        var path = await files.SaveAsync(file, "return-assets/receipts");
        var update = Builders<ReturnAsset>.Update.Set(r => r.ReturnReceiptFilePath, path).Set(r => r.UpdatedAt, DateTime.UtcNow);
        await db.ReturnAssets.UpdateOneAsync(r => r.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Receipt uploaded.");
    }

    private async Task<ReturnAssetDto> BuildReturnDtoAsync(ReturnAsset ra)
    {
        var et   = await db.EmploymentTypes.Find(e => e.Id == ra.EmploymentTypeId).FirstOrDefaultAsync();
        var emp  = await db.Employees.Find(e => e.Id == ra.EmployeeId && !e.IsDeleted).FirstOrDefaultAsync();
        var hod  = ra.HodEmployeeId.HasValue ? await db.Employees.Find(e => e.Id == ra.HodEmployeeId.Value).FirstOrDefaultAsync() : null;
        var dept = emp?.DepartmentId.HasValue == true ? await db.Departments.Find(d => d.Id == emp.DepartmentId!.Value).FirstOrDefaultAsync() : null;
        var loc  = emp?.LocationId.HasValue == true ? await db.Locations.Find(l => l.Id == emp.LocationId!.Value).FirstOrDefaultAsync() : null;
        var sub  = emp?.SubLocationId.HasValue == true ? await db.SubLocations.Find(s => s.Id == emp.SubLocationId!.Value).FirstOrDefaultAsync() : null;

        var items    = await db.ReturnAssetItems.Find(i => i.ReturnAssetId == ra.Id).ToListAsync();
        var assetIds = items.Select(i => i.AssetId).ToList();
        var assets   = assetIds.Count > 0 ? (await db.Assets.Find(a => assetIds.Contains(a.Id)).ToListAsync()).ToDictionary(a => a.Id) : new();
        var atIds    = assets.Values.Select(a => a.AssetTypeId).Distinct().ToList();
        var ats      = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();

        return new ReturnAssetDto
        {
            Id = ra.Id, ReturnedOn = ra.ReturnedOn,
            EmploymentType = et?.Name ?? string.Empty,
            EmployeeName = emp?.Name ?? string.Empty, CpfNo = emp?.CpfNo,
            HodCpfNo = hod?.CpfNo, Designation = emp?.Designation,
            Department = dept?.Name, Location = loc?.Name, SubLocation = sub?.Name,
            ReturnReceiptFilePath = ra.ReturnReceiptFilePath,
            Items = items.Select(i => {
                assets.TryGetValue(i.AssetId, out var a);
                ats.TryGetValue(a?.AssetTypeId ?? 0, out var at);
                return new IssueAssetItemDto
                {
                    Id = i.Id, AssetId = i.AssetId,
                    AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
                    SerialNo = a?.SerialNo ?? string.Empty, BarcodeId = a?.BarcodeId, SapAssetId = a?.SapAssetId, IsReturned = true
                };
            }).ToList()
        };
    }
}
