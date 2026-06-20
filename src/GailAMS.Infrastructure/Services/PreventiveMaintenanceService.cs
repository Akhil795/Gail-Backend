using GailAMS.Application.Common;
using GailAMS.Application.DTOs.PM;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class PreventiveMaintenanceService(MongoDbContext db) : IPreventiveMaintenanceService
{
    public async Task<ApiResponse<List<PreventiveMaintenanceDto>>> GetAllAsync(PagedRequest req)
    {
        var filter = Builders<PreventiveMaintenance>.Filter.Eq(pm => pm.IsDeleted, false);
        var total  = (int)await db.PreventiveMaintenances.CountDocumentsAsync(filter);
        var pms    = await db.PreventiveMaintenances.Find(filter)
            .Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        var atIds = pms.Select(pm => pm.AssetTypeId).Distinct().ToList();
        var ats   = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id) && !at.IsDeleted).ToListAsync()).ToDictionary(at => at.Id) : new();

        if (!string.IsNullOrWhiteSpace(req.Q))
        {
            var s = req.Q;
            pms = pms.Where(pm =>
                ats.TryGetValue(pm.AssetTypeId, out var at) &&
                (at.Name.Contains(s, StringComparison.OrdinalIgnoreCase) || at.Make.Contains(s, StringComparison.OrdinalIgnoreCase))).ToList();
            total = pms.Count;
        }

        var dtos = pms.Select(pm => {
            ats.TryGetValue(pm.AssetTypeId, out var at);
            return ToDto(pm, at);
        }).ToList();
        return ApiResponse<List<PreventiveMaintenanceDto>>.OkPaged(dtos, req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<PreventiveMaintenanceDto>> GetByIdAsync(int id)
    {
        var pm = await db.PreventiveMaintenances.Find(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("PM record not found.");
        var at = await db.AssetTypes.Find(a => a.Id == pm.AssetTypeId && !a.IsDeleted).FirstOrDefaultAsync();
        return ApiResponse<PreventiveMaintenanceDto>.Ok(ToDto(pm, at));
    }

    public async Task<ApiResponse<PreventiveMaintenanceDto>> CreateAsync(CreatePreventiveMaintenanceRequest req)
    {
        var pm = new PreventiveMaintenance
        {
            Id = await db.GetNextIdAsync("preventiveMaintenances"),
            AssetTypeId = req.AssetTypeId, PmScheduleFrequencyMonths = req.PmScheduleFrequencyMonths,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.PreventiveMaintenances.InsertOneAsync(pm);
        var at = await db.AssetTypes.Find(a => a.Id == pm.AssetTypeId).FirstOrDefaultAsync();
        return ApiResponse<PreventiveMaintenanceDto>.Ok(ToDto(pm, at), "PM schedule created.");
    }

    public async Task<ApiResponse<PreventiveMaintenanceDto>> UpdateAsync(int id, UpdatePreventiveMaintenanceRequest req)
    {
        var exists = await db.PreventiveMaintenances.Find(x => x.Id == id && !x.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("PM record not found.");
        var update = Builders<PreventiveMaintenance>.Update
            .Set(pm => pm.AssetTypeId, req.AssetTypeId)
            .Set(pm => pm.PmScheduleFrequencyMonths, req.PmScheduleFrequencyMonths)
            .Set(pm => pm.UpdatedAt, DateTime.UtcNow);
        await db.PreventiveMaintenances.UpdateOneAsync(x => x.Id == id, update);
        var pm = await db.PreventiveMaintenances.Find(x => x.Id == id).FirstAsync();
        var at = await db.AssetTypes.Find(a => a.Id == pm.AssetTypeId).FirstOrDefaultAsync();
        return ApiResponse<PreventiveMaintenanceDto>.Ok(ToDto(pm, at), "PM schedule updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.PreventiveMaintenances.Find(x => x.Id == id && !x.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("PM record not found.");
        var update = Builders<PreventiveMaintenance>.Update.Set(pm => pm.IsDeleted, true).Set(pm => pm.UpdatedAt, DateTime.UtcNow);
        await db.PreventiveMaintenances.UpdateOneAsync(x => x.Id == id, update);
        return ApiResponse<bool>.Ok(true, "PM schedule deleted.");
    }

    private static PreventiveMaintenanceDto ToDto(PreventiveMaintenance pm, AssetType? at) => new()
    {
        Id = pm.Id, AssetTypeId = pm.AssetTypeId,
        AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
        ContractNo = at?.VendorContractNo ?? string.Empty, VendorName = at?.VendorName,
        WarrantyAmcStartDate = at?.WarrantyAmcStartDate, WarrantyAmcEndDate = at?.WarrantyAmcEndDate,
        PmScheduleFrequencyMonths = pm.PmScheduleFrequencyMonths, CreatedAt = pm.CreatedAt
    };
}
