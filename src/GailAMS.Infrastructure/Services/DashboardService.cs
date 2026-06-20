using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Dashboard;
using GailAMS.Application.Interfaces;
using GailAMS.Infrastructure.Data;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class DashboardService(MongoDbContext db) : IDashboardService
{
    public async Task<ApiResponse<DashboardStatsDto>> GetStatsAsync()
    {
        var totalAssets      = (int)await db.Assets.CountDocumentsAsync(a => !a.IsDeleted);
        var totalConsumables = (int)await db.Consumables.CountDocumentsAsync(c => !c.IsDeleted);
        var pmCount          = (int)await db.PreventiveMaintenances.CountDocumentsAsync(pm => !pm.IsDeleted);
        var totalUsers       = (int)await db.Users.CountDocumentsAsync(u => !u.IsDeleted);
        var totalEmployees   = (int)await db.Employees.CountDocumentsAsync(e => !e.IsDeleted);
        var lowStock         = (int)await db.Consumables.CountDocumentsAsync(c => !c.IsDeleted && c.StockQty <= c.LowStockThreshold);
        var availCons        = (int)await db.Consumables.CountDocumentsAsync(c => !c.IsDeleted && c.StockQty > 0);

        var today         = DateOnly.FromDateTime(DateTime.UtcNow);
        var allAssetTypes = await db.AssetTypes.Find(at => !at.IsDeleted && at.ProductiveLife != null && at.ProductiveLife != string.Empty).ToListAsync();
        var buybackCount  = allAssetTypes.Count(at =>
        {
            if (!int.TryParse(at.ProductiveLife, out var years)) return false;
            if (at.WarrantyAmcStartDate == null) return false;
            return at.WarrantyAmcStartDate.Value.AddYears(years) <= today;
        });

        return ApiResponse<DashboardStatsDto>.Ok(new DashboardStatsDto
        {
            TotalAssets = totalAssets, TotalConsumables = totalConsumables,
            PreventiveMaintenance = pmCount, Buyback = buybackCount,
            AvailableConsumables = availCons, LowStockConsumables = lowStock,
            TotalUsers = totalUsers, TotalEmployees = totalEmployees
        });
    }
}
