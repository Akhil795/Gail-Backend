using GailAMS.Application.Common;
using GailAMS.Application.DTOs.PM;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class PmActivityService(MongoDbContext db, FileStorageService files) : IPmActivityService
{
    public async Task<ApiResponse<List<PmActivityDto>>> GetAllAsync(PagedRequest req, int? employeeId, int? pmId)
    {
        var filter = Builders<PmActivity>.Filter.Empty;
        if (employeeId.HasValue) filter &= Builders<PmActivity>.Filter.Eq(a => a.EmployeeId, employeeId.Value);
        if (pmId.HasValue) filter &= Builders<PmActivity>.Filter.Eq(a => a.PreventiveMaintenanceId, pmId.Value);

        var total = (int)await db.PmActivities.CountDocumentsAsync(filter);
        var items = await db.PmActivities.Find(filter)
            .SortByDescending(a => a.PmDoneDate).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();
        var dtos = await Task.WhenAll(items.Select(BuildDtoAsync));
        return ApiResponse<List<PmActivityDto>>.OkPaged(dtos.ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<PmActivityDto>> CreateAsync(CreatePmActivityRequest req, IFormFile? report)
    {
        var activity = new PmActivity
        {
            Id = await db.GetNextIdAsync("pmActivities"),
            PreventiveMaintenanceId = req.PreventiveMaintenanceId, EmployeeId = req.EmployeeId,
            PmDoneBy = req.PmDoneBy, PmDoneDate = req.PmDoneDate ?? DateTime.UtcNow,
            PmReportFilePath = await files.SaveAsync(report, "pm-activities/reports"),
            CreatedAt = DateTime.UtcNow
        };
        await db.PmActivities.InsertOneAsync(activity);
        return ApiResponse<PmActivityDto>.Ok(await BuildDtoAsync(activity), "PM activity recorded.");
    }

    public async Task<ApiResponse<List<PmActivityDto>>> GetPrintFormatAsync(int employeeId)
    {
        var items = await db.PmActivities.Find(a => a.EmployeeId == employeeId)
            .SortByDescending(a => a.PmDoneDate).ToListAsync();
        var dtos = await Task.WhenAll(items.Select(BuildDtoAsync));
        return ApiResponse<List<PmActivityDto>>.Ok(dtos.ToList());
    }

    private async Task<PmActivityDto> BuildDtoAsync(PmActivity a)
    {
        var pm  = await db.PreventiveMaintenances.Find(x => x.Id == a.PreventiveMaintenanceId).FirstOrDefaultAsync();
        var at  = pm != null ? await db.AssetTypes.Find(x => x.Id == pm.AssetTypeId).FirstOrDefaultAsync() : null;
        var emp = await db.Employees.Find(e => e.Id == a.EmployeeId).FirstOrDefaultAsync();
        return new PmActivityDto
        {
            Id = a.Id, PreventiveMaintenanceId = a.PreventiveMaintenanceId,
            AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
            EmployeeName = emp?.Name ?? string.Empty, CpfNo = emp?.CpfNo,
            PmDoneBy = a.PmDoneBy, PmReportFilePath = a.PmReportFilePath,
            PmDoneDate = a.PmDoneDate, CreatedAt = a.CreatedAt
        };
    }
}
