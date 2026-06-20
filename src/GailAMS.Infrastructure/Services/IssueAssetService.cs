using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class IssueAssetService(MongoDbContext db, FileStorageService files) : IIssueAssetService
{
    public async Task<ApiResponse<List<IssueAssetDto>>> GetAllAsync(PagedRequest req, int? employmentTypeId, int? employeeId)
    {
        var filter = Builders<IssueAsset>.Filter.Eq(ia => ia.IsDeleted, false);
        if (employmentTypeId.HasValue) filter &= Builders<IssueAsset>.Filter.Eq(ia => ia.EmploymentTypeId, employmentTypeId.Value);
        if (employeeId.HasValue) filter &= Builders<IssueAsset>.Filter.Eq(ia => ia.EmployeeId, employeeId.Value);

        var total     = (int)await db.IssueAssets.CountDocumentsAsync(filter);
        var issueAssets = await db.IssueAssets.Find(filter)
            .SortByDescending(ia => ia.IssuedOn).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        if (!string.IsNullOrWhiteSpace(req.Q))
        {
            var empIds  = issueAssets.Select(ia => ia.EmployeeId).Distinct().ToList();
            var empMap  = empIds.Count > 0 ? (await db.Employees.Find(e => empIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();
            issueAssets = issueAssets.Where(ia =>
                empMap.TryGetValue(ia.EmployeeId, out var emp) &&
                (emp.Name.Contains(req.Q, StringComparison.OrdinalIgnoreCase) ||
                 (emp.CpfNo != null && emp.CpfNo.Contains(req.Q, StringComparison.OrdinalIgnoreCase)))).ToList();
            total = issueAssets.Count;
        }

        var dtos = await Task.WhenAll(issueAssets.Select(BuildIssueDtoAsync));
        return ApiResponse<List<IssueAssetDto>>.OkPaged(dtos.ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<IssueAssetDto>> GetByIdAsync(int id)
    {
        var ia = await db.IssueAssets.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Issue record not found.");
        return ApiResponse<IssueAssetDto>.Ok(await BuildIssueDtoAsync(ia));
    }

    public async Task<ApiResponse<IssueAssetDto>> CreateAsync(CreateIssueAssetRequest req)
    {
        foreach (var item in req.Items)
        {
            var asset = await db.Assets.Find(a => a.Id == item.AssetId && !a.IsDeleted).FirstOrDefaultAsync()
                ?? throw new KeyNotFoundException($"Asset {item.AssetId} not found.");
            if (asset.Status != "Available") throw new InvalidOperationException($"Asset {asset.SerialNo} is not available.");
        }

        using var session = await db.Client.StartSessionAsync();
        session.StartTransaction();
        try
        {
            var issue = new IssueAsset
            {
                Id = await db.GetNextIdAsync("issueAssets"),
                IssuedOn = DateTime.UtcNow, EmploymentTypeId = req.EmploymentTypeId,
                EmployeeId = req.EmployeeId, HodEmployeeId = req.HodEmployeeId,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
            };
            await db.IssueAssets.InsertOneAsync(session, issue);

            foreach (var item in req.Items)
            {
                var issueItem = new IssueAssetItem
                {
                    Id = await db.GetNextIdAsync("issueAssetItems"),
                    IssueAssetId = issue.Id, AssetId = item.AssetId,
                    StandbyReplacement = item.StandbyReplacement, IsCommon = item.IsCommon, Remarks = item.Remarks
                };
                await db.IssueAssetItems.InsertOneAsync(session, issueItem);
                var upd = Builders<Asset>.Update.Set(a => a.Status, "Issued").Set(a => a.UpdatedAt, DateTime.UtcNow);
                await db.Assets.UpdateOneAsync(session, a => a.Id == item.AssetId, upd);
            }
            await session.CommitTransactionAsync();
            return ApiResponse<IssueAssetDto>.Ok(await BuildIssueDtoAsync(issue), "Assets issued successfully.");
        }
        catch
        {
            await session.AbortTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<bool>> UploadRequisitionAsync(int id, IFormFile file)
    {
        var ia = await db.IssueAssets.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Issue record not found.");
        files.Delete(ia.RequisitionFilePath);
        var path = await files.SaveAsync(file, "issue-assets/requisitions");
        var update = Builders<IssueAsset>.Update.Set(ia2 => ia2.RequisitionFilePath, path).Set(ia2 => ia2.UpdatedAt, DateTime.UtcNow);
        await db.IssueAssets.UpdateOneAsync(x => x.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Requisition uploaded.");
    }

    public async Task<ApiResponse<bool>> UploadReceiptAsync(int id, IFormFile file)
    {
        var ia = await db.IssueAssets.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Issue record not found.");
        files.Delete(ia.ReceiptFilePath);
        var path = await files.SaveAsync(file, "issue-assets/receipts");
        var update = Builders<IssueAsset>.Update.Set(ia2 => ia2.ReceiptFilePath, path).Set(ia2 => ia2.UpdatedAt, DateTime.UtcNow);
        await db.IssueAssets.UpdateOneAsync(x => x.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Receipt uploaded.");
    }

    public async Task<ApiResponse<IssueAssetDto>> GetPrintReceiptAsync(int id)
    {
        var ia = await db.IssueAssets.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Issue record not found.");
        return ApiResponse<IssueAssetDto>.Ok(await BuildIssueDtoAsync(ia));
    }

    public async Task<ApiResponse<List<PendingAssetDto>>> GetPendingAsync(int employmentTypeId, int employeeId)
    {
        var issueAssets = await db.IssueAssets.Find(ia =>
            ia.EmploymentTypeId == employmentTypeId && ia.EmployeeId == employeeId && !ia.IsDeleted).ToListAsync();
        var issueAssetIds = issueAssets.Select(ia => ia.Id).ToList();
        var items = await db.IssueAssetItems.Find(i => issueAssetIds.Contains(i.IssueAssetId) && !i.IsReturned).ToListAsync();

        var assetIds = items.Select(i => i.AssetId).Distinct().ToList();
        var assets   = assetIds.Count > 0 ? (await db.Assets.Find(a => assetIds.Contains(a.Id)).ToListAsync()).ToDictionary(a => a.Id) : new();
        var atIds    = assets.Values.Select(a => a.AssetTypeId).Distinct().ToList();
        var ats      = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();
        var iaMap    = issueAssets.ToDictionary(ia => ia.Id);

        var result = items.Select(i =>
        {
            assets.TryGetValue(i.AssetId, out var a);
            ats.TryGetValue(a?.AssetTypeId ?? 0, out var at);
            iaMap.TryGetValue(i.IssueAssetId, out var ia);
            return new PendingAssetDto
            {
                IssueAssetItemId = i.Id, AssetId = i.AssetId,
                AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
                SerialNo = a?.SerialNo ?? string.Empty, BarcodeId = a?.BarcodeId, SapAssetId = a?.SapAssetId,
                IssuedOn = ia?.IssuedOn ?? DateTime.MinValue
            };
        }).ToList();

        return ApiResponse<List<PendingAssetDto>>.Ok(result);
    }

    private async Task<IssueAssetDto> BuildIssueDtoAsync(IssueAsset ia)
    {
        var et    = await db.EmploymentTypes.Find(e => e.Id == ia.EmploymentTypeId).FirstOrDefaultAsync();
        var emp   = await db.Employees.Find(e => e.Id == ia.EmployeeId && !e.IsDeleted).FirstOrDefaultAsync();
        var hod   = ia.HodEmployeeId.HasValue ? await db.Employees.Find(e => e.Id == ia.HodEmployeeId.Value).FirstOrDefaultAsync() : null;
        var dept  = emp?.DepartmentId.HasValue == true ? await db.Departments.Find(d => d.Id == emp.DepartmentId!.Value).FirstOrDefaultAsync() : null;
        var loc   = emp?.LocationId.HasValue == true ? await db.Locations.Find(l => l.Id == emp.LocationId!.Value).FirstOrDefaultAsync() : null;
        var sub   = emp?.SubLocationId.HasValue == true ? await db.SubLocations.Find(s => s.Id == emp.SubLocationId!.Value).FirstOrDefaultAsync() : null;

        var items = await db.IssueAssetItems.Find(i => i.IssueAssetId == ia.Id).ToListAsync();
        var assetIds = items.Select(i => i.AssetId).ToList();
        var assets   = assetIds.Count > 0 ? (await db.Assets.Find(a => assetIds.Contains(a.Id)).ToListAsync()).ToDictionary(a => a.Id) : new();
        var atIds    = assets.Values.Select(a => a.AssetTypeId).Distinct().ToList();
        var ats      = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();

        return new IssueAssetDto
        {
            Id = ia.Id, IssuedOn = ia.IssuedOn, EmploymentType = et?.Name ?? string.Empty,
            EmployeeId = ia.EmployeeId, EmployeeName = emp?.Name ?? string.Empty, CpfNo = emp?.CpfNo,
            HodCpfNo = hod?.CpfNo, Designation = emp?.Designation, Department = dept?.Name,
            Location = loc?.Name, SubLocation = sub?.Name,
            RequisitionFilePath = ia.RequisitionFilePath, ReceiptFilePath = ia.ReceiptFilePath,
            Items = items.Select(i => {
                assets.TryGetValue(i.AssetId, out var a);
                ats.TryGetValue(a?.AssetTypeId ?? 0, out var at);
                return new IssueAssetItemDto
                {
                    Id = i.Id, AssetId = i.AssetId,
                    AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
                    SerialNo = a?.SerialNo ?? string.Empty, BarcodeId = a?.BarcodeId, SapAssetId = a?.SapAssetId,
                    StandbyReplacement = i.StandbyReplacement, IsCommon = i.IsCommon, Remarks = i.Remarks, IsReturned = i.IsReturned
                };
            }).ToList()
        };
    }
}
