using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Consumable;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class IssueConsumableService(MongoDbContext db, FileStorageService files) : IIssueConsumableService
{
    public async Task<ApiResponse<List<IssueConsumableDto>>> GetAllAsync(PagedRequest req, int? employmentTypeId, int? employeeId)
    {
        var filter = Builders<IssueConsumable>.Filter.Eq(ic => ic.IsDeleted, false);
        if (employmentTypeId.HasValue) filter &= Builders<IssueConsumable>.Filter.Eq(ic => ic.EmploymentTypeId, employmentTypeId.Value);
        if (employeeId.HasValue) filter &= Builders<IssueConsumable>.Filter.Eq(ic => ic.EmployeeId, employeeId.Value);

        var total = (int)await db.IssueConsumables.CountDocumentsAsync(filter);
        var items = await db.IssueConsumables.Find(filter)
            .SortByDescending(ic => ic.IssuedOn).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();
        var dtos = await Task.WhenAll(items.Select(BuildIssueDtoAsync));
        return ApiResponse<List<IssueConsumableDto>>.OkPaged(dtos.ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<IssueConsumableDto>> GetByIdAsync(int id)
    {
        var ic = await db.IssueConsumables.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Issue consumable record not found.");
        return ApiResponse<IssueConsumableDto>.Ok(await BuildIssueDtoAsync(ic));
    }

    public async Task<ApiResponse<IssueConsumableDto>> CreateAsync(CreateIssueConsumableRequest req)
    {
        foreach (var item in req.Items)
        {
            var c = await db.Consumables.Find(x => x.Id == item.ConsumableId && !x.IsDeleted).FirstOrDefaultAsync()
                ?? throw new KeyNotFoundException($"Consumable {item.ConsumableId} not found.");
            if (c.StockQty < item.AllotQty)
                throw new InvalidOperationException($"Insufficient stock for {c.ConsumableType} (available: {c.StockQty}).");
        }

        using var session = await db.Client.StartSessionAsync();
        session.StartTransaction();
        try
        {
            var issue = new IssueConsumable
            {
                Id = await db.GetNextIdAsync("issueConsumables"),
                IssuedOn = DateTime.UtcNow, EmploymentTypeId = req.EmploymentTypeId,
                EmployeeId = req.EmployeeId, HodEmployeeId = req.HodEmployeeId,
                CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
            };
            await db.IssueConsumables.InsertOneAsync(session, issue);

            foreach (var item in req.Items)
            {
                await db.IssueConsumableItems.InsertOneAsync(session, new IssueConsumableItem
                {
                    Id = await db.GetNextIdAsync("issueConsumableItems"),
                    IssueConsumableId = issue.Id, ConsumableId = item.ConsumableId,
                    AllotQty = item.AllotQty, ConsumableSn = item.ConsumableSn, Remarks = item.Remarks
                });
                var upd = Builders<Consumable>.Update.Inc(c => c.StockQty, -item.AllotQty).Set(c => c.UpdatedAt, DateTime.UtcNow);
                await db.Consumables.UpdateOneAsync(session, c => c.Id == item.ConsumableId, upd);
            }
            await session.CommitTransactionAsync();
            return ApiResponse<IssueConsumableDto>.Ok(await BuildIssueDtoAsync(issue), "Consumables issued successfully.");
        }
        catch
        {
            await session.AbortTransactionAsync();
            throw;
        }
    }

    public async Task<ApiResponse<bool>> UploadRequisitionAsync(int id, IFormFile file)
    {
        var ic = await db.IssueConsumables.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Issue consumable record not found.");
        files.Delete(ic.RequisitionFilePath);
        var path = await files.SaveAsync(file, "issue-consumables/requisitions");
        var update = Builders<IssueConsumable>.Update.Set(x => x.RequisitionFilePath, path).Set(x => x.UpdatedAt, DateTime.UtcNow);
        await db.IssueConsumables.UpdateOneAsync(x => x.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Requisition uploaded.");
    }

    public async Task<ApiResponse<bool>> UploadReceiptAsync(int id, IFormFile file)
    {
        var ic = await db.IssueConsumables.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Issue consumable record not found.");
        files.Delete(ic.ReceiptFilePath);
        var path = await files.SaveAsync(file, "issue-consumables/receipts");
        var update = Builders<IssueConsumable>.Update.Set(x => x.ReceiptFilePath, path).Set(x => x.UpdatedAt, DateTime.UtcNow);
        await db.IssueConsumables.UpdateOneAsync(x => x.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Receipt uploaded.");
    }

    private async Task<IssueConsumableDto> BuildIssueDtoAsync(IssueConsumable ic)
    {
        var et   = await db.EmploymentTypes.Find(e => e.Id == ic.EmploymentTypeId).FirstOrDefaultAsync();
        var emp  = await db.Employees.Find(e => e.Id == ic.EmployeeId && !e.IsDeleted).FirstOrDefaultAsync();
        var hod  = ic.HodEmployeeId.HasValue ? await db.Employees.Find(e => e.Id == ic.HodEmployeeId.Value).FirstOrDefaultAsync() : null;
        var dept = emp?.DepartmentId.HasValue == true ? await db.Departments.Find(d => d.Id == emp.DepartmentId!.Value).FirstOrDefaultAsync() : null;
        var loc  = emp?.LocationId.HasValue == true ? await db.Locations.Find(l => l.Id == emp.LocationId!.Value).FirstOrDefaultAsync() : null;
        var sub  = emp?.SubLocationId.HasValue == true ? await db.SubLocations.Find(s => s.Id == emp.SubLocationId!.Value).FirstOrDefaultAsync() : null;

        var items       = await db.IssueConsumableItems.Find(i => i.IssueConsumableId == ic.Id).ToListAsync();
        var consIds     = items.Select(i => i.ConsumableId).ToList();
        var consumables = consIds.Count > 0 ? (await db.Consumables.Find(c => consIds.Contains(c.Id)).ToListAsync()).ToDictionary(c => c.Id) : new();
        var atIds       = consumables.Values.Where(c => c.AssetTypeId.HasValue).Select(c => c.AssetTypeId!.Value).Distinct().ToList();
        var ats         = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();

        return new IssueConsumableDto
        {
            Id = ic.Id, IssuedOn = ic.IssuedOn, EmploymentType = et?.Name ?? string.Empty,
            EmployeeName = emp?.Name ?? string.Empty, CpfNo = emp?.CpfNo,
            HodCpfNo = hod?.CpfNo, Designation = emp?.Designation,
            Department = dept?.Name, Location = loc?.Name, SubLocation = sub?.Name,
            RequisitionFilePath = ic.RequisitionFilePath, ReceiptFilePath = ic.ReceiptFilePath,
            Items = items.Select(i => {
                consumables.TryGetValue(i.ConsumableId, out var c);
                AssetType? at = null;
                if (c?.AssetTypeId.HasValue == true) ats.TryGetValue(c.AssetTypeId.Value, out at);
                return new IssueConsumableItemDto
                {
                    Id = i.Id, ConsumableId = i.ConsumableId,
                    ConsumableType = c?.ConsumableType ?? string.Empty,
                    ConsumableMake = c?.ConsumableMake ?? string.Empty,
                    ConsumableModel = c?.ConsumableModel ?? string.Empty,
                    AssetTypeName = at?.Name, AssetMake = at?.Make, AssetModel = at?.Model,
                    AllotQty = i.AllotQty, ConsumableSn = i.ConsumableSn, Remarks = i.Remarks
                };
            }).ToList()
        };
    }
}
