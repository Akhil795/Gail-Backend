using ClosedXML.Excel;
using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Reports;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class ReportService(MongoDbContext db) : IReportService
{
    public async Task<ApiResponse<List<UserReportRow>>> GetUsersAsync(UserReportFilter f)
    {
        var users = await db.Users.Find(u => !u.IsDeleted).SortBy(u => u.Name).ToListAsync();

        if (f.DepartmentId.HasValue)
        {
            var roleDepts   = await db.RoleDepartments.Find(rd => rd.DepartmentId == f.DepartmentId.Value).ToListAsync();
            var roleIds     = roleDepts.Select(rd => rd.RoleId).ToHashSet();
            users           = users.Where(u => u.RoleId.HasValue && roleIds.Contains(u.RoleId.Value)).ToList();
        }
        if (f.LocationId.HasValue)
        {
            var roleLocs = await db.RoleLocations.Find(rl => rl.LocationId == f.LocationId.Value).ToListAsync();
            var roleIds  = roleLocs.Select(rl => rl.RoleId).ToHashSet();
            users        = users.Where(u => u.RoleId.HasValue && roleIds.Contains(u.RoleId.Value)).ToList();
        }

        var roleIdList = users.Where(u => u.RoleId.HasValue).Select(u => u.RoleId!.Value).Distinct().ToList();
        var roles      = roleIdList.Count > 0 ? (await db.Roles.Find(r => roleIdList.Contains(r.Id) && !r.IsDeleted).ToListAsync()).ToDictionary(r => r.Id) : new();

        var rows = users.Select(u => new UserReportRow
        {
            Id = u.Id, Username = u.Username, FullName = u.Name,
            Role = u.RoleId.HasValue && roles.TryGetValue(u.RoleId.Value, out var r) ? r.Name : string.Empty,
            IsActive = u.IsActive, CreatedAt = u.CreatedAt
        }).ToList();
        return ApiResponse<List<UserReportRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<EmployeeReportRow>>> GetEmployeesAsync(EmployeeReportFilter f)
    {
        var filter = Builders<Employee>.Filter.Eq(e => e.IsDeleted, false);
        if (f.EmploymentTypeId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.EmploymentTypeId, f.EmploymentTypeId.Value);
        if (f.LocationId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.LocationId, f.LocationId.Value);
        if (f.SubLocationId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.SubLocationId, f.SubLocationId.Value);
        if (f.DepartmentId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.DepartmentId, f.DepartmentId.Value);
        if (!string.IsNullOrWhiteSpace(f.Grade)) filter &= Builders<Employee>.Filter.Eq(e => e.Grade, f.Grade);
        if (!string.IsNullOrWhiteSpace(f.Designation)) filter &= Builders<Employee>.Filter.Eq(e => e.Designation, f.Designation);
        if (f.JoiningFrom.HasValue) filter &= Builders<Employee>.Filter.Gte(e => e.JoiningDate, DateOnly.FromDateTime(f.JoiningFrom.Value));
        if (f.JoiningTo.HasValue) filter &= Builders<Employee>.Filter.Lte(e => e.JoiningDate, DateOnly.FromDateTime(f.JoiningTo.Value));
        if (f.DobFrom.HasValue) filter &= Builders<Employee>.Filter.Gte(e => e.DateOfBirth, DateOnly.FromDateTime(f.DobFrom.Value));
        if (f.DobTo.HasValue) filter &= Builders<Employee>.Filter.Lte(e => e.DateOfBirth, DateOnly.FromDateTime(f.DobTo.Value));

        var emps = await db.Employees.Find(filter).SortBy(e => e.Name).ToListAsync();
        var (etMap, deptMap, locMap, subMap) = await LoadEmployeeLookupMapsAsync(emps);

        var rows = emps.Select(e => new EmployeeReportRow
        {
            Id = e.Id, Name = e.Name, CpfNo = e.CpfNo,
            EmploymentType = etMap.TryGetValue(e.EmploymentTypeId, out var et) ? et.Name : string.Empty,
            Designation = e.Designation,
            Department = e.DepartmentId.HasValue && deptMap.TryGetValue(e.DepartmentId.Value, out var d) ? d.Name : null,
            Grade = e.Grade,
            Location = e.LocationId.HasValue && locMap.TryGetValue(e.LocationId.Value, out var l) ? l.Name : null,
            SubLocation = e.SubLocationId.HasValue && subMap.TryGetValue(e.SubLocationId.Value, out var s) ? s.Name : null,
            ContactNo = e.ContactNo, Email = e.Email,
            DateOfBirth = e.DateOfBirth, JoiningDate = e.JoiningDate, TerminationDate = e.TerminationDate
        }).ToList();
        return ApiResponse<List<EmployeeReportRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<AssetReportRow>>> GetAssetsAsync(AssetReportFilter f)
    {
        var filter = Builders<Asset>.Filter.Eq(a => a.IsDeleted, false);
        if (f.StoreId.HasValue) filter &= Builders<Asset>.Filter.Eq(a => a.StoreId, f.StoreId.Value);
        if (!string.IsNullOrWhiteSpace(f.Allocation) && f.Allocation != "All") filter &= Builders<Asset>.Filter.Eq(a => a.Status, f.Allocation);

        var assets = await db.Assets.Find(filter).SortBy(a => a.Id).ToListAsync();

        var atFilter = Builders<AssetType>.Filter.Eq(at => at.IsDeleted, false);
        if (f.AssetTypeId.HasValue) atFilter &= Builders<AssetType>.Filter.Eq(at => at.Id, f.AssetTypeId.Value);
        if (!string.IsNullOrWhiteSpace(f.Make)) atFilter &= Builders<AssetType>.Filter.Eq(at => at.Make, f.Make);
        if (!string.IsNullOrWhiteSpace(f.Model)) atFilter &= Builders<AssetType>.Filter.Eq(at => at.Model, f.Model);
        if (!string.IsNullOrWhiteSpace(f.WarrantyStatus)) atFilter &= Builders<AssetType>.Filter.Eq(at => at.WarrantyAmcStatus, f.WarrantyStatus);
        if (f.LocationId.HasValue) atFilter &= Builders<AssetType>.Filter.Eq(at => at.LocationId, f.LocationId.Value);

        var allAts    = (await db.AssetTypes.Find(atFilter).ToListAsync()).ToDictionary(at => at.Id);
        if (f.AssetTypeId.HasValue || !string.IsNullOrWhiteSpace(f.Make) || !string.IsNullOrWhiteSpace(f.Model) || !string.IsNullOrWhiteSpace(f.WarrantyStatus) || f.LocationId.HasValue)
            assets = assets.Where(a => allAts.ContainsKey(a.AssetTypeId)).ToList();

        var storeIds = assets.Select(a => a.StoreId).Distinct().ToList();
        var stores   = storeIds.Count > 0 ? (await db.Stores.Find(s => storeIds.Contains(s.Id)).ToListAsync()).ToDictionary(s => s.Id) : new();

        var issuedIds  = assets.Where(a => a.Status == "Issued").Select(a => a.Id).ToList();
        var activeItems = issuedIds.Count > 0
            ? await db.IssueAssetItems.Find(i => issuedIds.Contains(i.AssetId) && !i.IsReturned).ToListAsync()
            : new();
        var issueAssetIds = activeItems.Select(i => i.IssueAssetId).Distinct().ToList();
        var issueAssets   = issueAssetIds.Count > 0
            ? (await db.IssueAssets.Find(ia => issueAssetIds.Contains(ia.Id)).ToListAsync()).ToDictionary(ia => ia.Id)
            : new();
        var empIds = issueAssets.Values.Select(ia => ia.EmployeeId).Distinct().ToList();
        var emps   = empIds.Count > 0 ? (await db.Employees.Find(e => empIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();
        var issueMap = activeItems.GroupBy(i => i.AssetId).ToDictionary(g => g.Key, g => g.First());

        var rows = assets.Select(a =>
        {
            allAts.TryGetValue(a.AssetTypeId, out var at);
            stores.TryGetValue(a.StoreId, out var store);
            Employee? issuedEmp = null;
            IssueAsset? ia = null;
            if (issueMap.TryGetValue(a.Id, out var ii))
            {
                issueAssets.TryGetValue(ii.IssueAssetId, out ia);
                if (ia != null) emps.TryGetValue(ia.EmployeeId, out issuedEmp);
            }
            return new AssetReportRow
            {
                Id = a.Id, AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
                SerialNo = a.SerialNo, SapAssetId = a.SapAssetId, BarcodeId = a.BarcodeId,
                StoreName = store?.Name ?? string.Empty, Status = a.Status,
                WarrantyAmcStatus = at?.WarrantyAmcStatus ?? string.Empty, WarrantyAmcEndDate = at?.WarrantyAmcEndDate,
                Acquisition = a.Acquisition, CreatedAt = a.CreatedAt,
                IssuedToEmployee = issuedEmp?.Name, IssuedToCpfNo = issuedEmp?.CpfNo, IssuedOn = ia?.IssuedOn
            };
        }).ToList();
        return ApiResponse<List<AssetReportRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<AssetTransferRow>>> GetAssetTransfersAsync(AssetTransferFilter f)
    {
        var filter = Builders<IssueAssetItem>.Filter.Empty;
        var issueAssetFilter = Builders<IssueAsset>.Filter.Eq(ia => ia.IsDeleted, false);
        if (f.EmployeeId.HasValue) issueAssetFilter &= Builders<IssueAsset>.Filter.Eq(ia => ia.EmployeeId, f.EmployeeId.Value);
        if (f.FromDate.HasValue) issueAssetFilter &= Builders<IssueAsset>.Filter.Gte(ia => ia.IssuedOn, f.FromDate.Value);
        if (f.ToDate.HasValue) issueAssetFilter &= Builders<IssueAsset>.Filter.Lte(ia => ia.IssuedOn, f.ToDate.Value);

        var issueAssets = await db.IssueAssets.Find(issueAssetFilter).ToListAsync();
        var iaIds       = issueAssets.Select(ia => ia.Id).ToList();
        var items       = iaIds.Count > 0 ? await db.IssueAssetItems.Find(i => iaIds.Contains(i.IssueAssetId)).ToListAsync() : new();

        if (f.AssetTypeId.HasValue)
        {
            var assetIds = (await db.Assets.Find(a => a.AssetTypeId == f.AssetTypeId.Value && !a.IsDeleted).ToListAsync()).Select(a => a.Id).ToHashSet();
            items        = items.Where(i => assetIds.Contains(i.AssetId)).ToList();
        }

        var assetIdList = items.Select(i => i.AssetId).Distinct().ToList();
        var assets      = assetIdList.Count > 0 ? (await db.Assets.Find(a => assetIdList.Contains(a.Id)).ToListAsync()).ToDictionary(a => a.Id) : new();
        var atIds       = assets.Values.Select(a => a.AssetTypeId).Distinct().ToList();
        var ats         = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();
        var iaMap       = issueAssets.ToDictionary(ia => ia.Id);
        var empIds      = issueAssets.Select(ia => ia.EmployeeId).Distinct().ToList();
        var emps        = empIds.Count > 0 ? (await db.Employees.Find(e => empIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();

        var rows = items.Select(i => {
            assets.TryGetValue(i.AssetId, out var a);
            ats.TryGetValue(a?.AssetTypeId ?? 0, out var at);
            iaMap.TryGetValue(i.IssueAssetId, out var ia);
            emps.TryGetValue(ia?.EmployeeId ?? 0, out var emp);
            return new AssetTransferRow
            {
                AssetId = i.AssetId, AssetTypeName = at?.Name ?? string.Empty,
                Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
                SerialNo = a?.SerialNo ?? string.Empty, BarcodeId = a?.BarcodeId,
                EmployeeName = emp?.Name ?? string.Empty, CpfNo = emp?.CpfNo,
                IssuedOn = ia?.IssuedOn ?? DateTime.MinValue, TransferType = "Issue"
            };
        }).OrderByDescending(r => r.IssuedOn).ToList();
        return ApiResponse<List<AssetTransferRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<IssueAssetReportRow>>> GetIssueAssetsAsync(IssueAssetReportFilter f)
    {
        var iaFilter = Builders<IssueAsset>.Filter.Eq(ia => ia.IsDeleted, false);
        if (f.EmploymentTypeId.HasValue) iaFilter &= Builders<IssueAsset>.Filter.Eq(ia => ia.EmploymentTypeId, f.EmploymentTypeId.Value);
        if (f.EmployeeId.HasValue) iaFilter &= Builders<IssueAsset>.Filter.Eq(ia => ia.EmployeeId, f.EmployeeId.Value);
        if (f.FromDate.HasValue) iaFilter &= Builders<IssueAsset>.Filter.Gte(ia => ia.IssuedOn, f.FromDate.Value);
        if (f.ToDate.HasValue) iaFilter &= Builders<IssueAsset>.Filter.Lte(ia => ia.IssuedOn, f.ToDate.Value);

        var issueAssets = await db.IssueAssets.Find(iaFilter).ToListAsync();
        var iaIds       = issueAssets.Select(ia => ia.Id).ToList();
        var items       = iaIds.Count > 0 ? await db.IssueAssetItems.Find(i => iaIds.Contains(i.IssueAssetId)).ToListAsync() : new();

        if (f.AssetTypeId.HasValue)
        {
            var assetIds = (await db.Assets.Find(a => a.AssetTypeId == f.AssetTypeId.Value && !a.IsDeleted).ToListAsync()).Select(a => a.Id).ToHashSet();
            items        = items.Where(i => assetIds.Contains(i.AssetId)).ToList();
        }

        var assetIds2 = items.Select(i => i.AssetId).Distinct().ToList();
        var assets    = assetIds2.Count > 0 ? (await db.Assets.Find(a => assetIds2.Contains(a.Id)).ToListAsync()).ToDictionary(a => a.Id) : new();
        var atIds     = assets.Values.Select(a => a.AssetTypeId).Distinct().ToList();
        var ats       = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();
        var iaMap     = issueAssets.ToDictionary(ia => ia.Id);
        var etIds     = issueAssets.Select(ia => ia.EmploymentTypeId).Distinct().ToList();
        var ets       = etIds.Count > 0 ? (await db.EmploymentTypes.Find(e => etIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();
        var empIds    = issueAssets.Select(ia => ia.EmployeeId).Distinct().ToList();
        var emps      = empIds.Count > 0 ? (await db.Employees.Find(e => empIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();
        var deptIds   = emps.Values.Where(e => e.DepartmentId.HasValue).Select(e => e.DepartmentId!.Value).Distinct().ToList();
        var depts     = deptIds.Count > 0 ? (await db.Departments.Find(d => deptIds.Contains(d.Id)).ToListAsync()).ToDictionary(d => d.Id) : new();
        var locIds    = emps.Values.Where(e => e.LocationId.HasValue).Select(e => e.LocationId!.Value).Distinct().ToList();
        var locs      = locIds.Count > 0 ? (await db.Locations.Find(l => locIds.Contains(l.Id)).ToListAsync()).ToDictionary(l => l.Id) : new();

        var rows = items.Select(i => {
            assets.TryGetValue(i.AssetId, out var a);
            ats.TryGetValue(a?.AssetTypeId ?? 0, out var at);
            iaMap.TryGetValue(i.IssueAssetId, out var ia);
            ets.TryGetValue(ia?.EmploymentTypeId ?? 0, out var et);
            emps.TryGetValue(ia?.EmployeeId ?? 0, out var emp);
            Department? dept = null;
            if (emp?.DepartmentId.HasValue == true) depts.TryGetValue(emp.DepartmentId.Value, out dept);
            Location? loc = null;
            if (emp?.LocationId.HasValue == true) locs.TryGetValue(emp.LocationId.Value, out loc);
            return new IssueAssetReportRow
            {
                IssueId = i.IssueAssetId, IssuedOn = ia?.IssuedOn ?? DateTime.MinValue,
                EmploymentType = et?.Name ?? string.Empty, EmployeeName = emp?.Name ?? string.Empty,
                CpfNo = emp?.CpfNo, Department = dept?.Name, Location = loc?.Name,
                AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
                SerialNo = a?.SerialNo ?? string.Empty, BarcodeId = a?.BarcodeId, IsReturned = i.IsReturned
            };
        }).OrderByDescending(r => r.IssuedOn).ToList();
        return ApiResponse<List<IssueAssetReportRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<ConsumableReportRow>>> GetConsumablesAsync(ConsumableReportFilter f)
    {
        var filter = Builders<Consumable>.Filter.Eq(c => c.IsDeleted, false);
        if (f.StoreId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.StoreId, f.StoreId.Value);
        if (f.AssetTypeId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.AssetTypeId, f.AssetTypeId.Value);
        if (!string.IsNullOrWhiteSpace(f.Make)) filter &= Builders<Consumable>.Filter.Eq(c => c.ConsumableMake, f.Make);
        if (!string.IsNullOrWhiteSpace(f.Model)) filter &= Builders<Consumable>.Filter.Eq(c => c.ConsumableModel, f.Model);

        var consumables = await db.Consumables.Find(filter).SortBy(c => c.ConsumableType).ToListAsync();
        var atIds       = consumables.Where(c => c.AssetTypeId.HasValue).Select(c => c.AssetTypeId!.Value).Distinct().ToList();
        var storeIds    = consumables.Select(c => c.StoreId).Distinct().ToList();
        var ats         = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();
        var stores      = storeIds.Count > 0 ? (await db.Stores.Find(s => storeIds.Contains(s.Id)).ToListAsync()).ToDictionary(s => s.Id) : new();

        var rows = consumables.Select(c => {
            AssetType? at = null;
            if (c.AssetTypeId.HasValue) ats.TryGetValue(c.AssetTypeId.Value, out at);
            stores.TryGetValue(c.StoreId, out var store);
            return new ConsumableReportRow
            {
                Id = c.Id, ConsumableType = c.ConsumableType, ConsumableMake = c.ConsumableMake,
                ConsumableModel = c.ConsumableModel, AssetTypeName = at?.Name,
                StoreName = store?.Name ?? string.Empty, ContractQty = c.ContractQty, StockQty = c.StockQty,
                LowStockThreshold = c.LowStockThreshold, IsLowStock = c.StockQty <= c.LowStockThreshold,
                WarrantyStatus = c.WarrantyStatus
            };
        }).ToList();
        return ApiResponse<List<ConsumableReportRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<ConsumableIssueReportRow>>> GetConsumableIssuesAsync(ConsumableIssueReportFilter f)
    {
        var icFilter = Builders<IssueConsumable>.Filter.Eq(ic => ic.IsDeleted, false);
        if (f.EmploymentTypeId.HasValue) icFilter &= Builders<IssueConsumable>.Filter.Eq(ic => ic.EmploymentTypeId, f.EmploymentTypeId.Value);
        if (f.EmployeeId.HasValue) icFilter &= Builders<IssueConsumable>.Filter.Eq(ic => ic.EmployeeId, f.EmployeeId.Value);
        if (f.FromDate.HasValue) icFilter &= Builders<IssueConsumable>.Filter.Gte(ic => ic.IssuedOn, f.FromDate.Value);
        if (f.ToDate.HasValue) icFilter &= Builders<IssueConsumable>.Filter.Lte(ic => ic.IssuedOn, f.ToDate.Value);

        var ics    = await db.IssueConsumables.Find(icFilter).ToListAsync();
        var icIds  = ics.Select(ic => ic.Id).ToList();
        var items  = icIds.Count > 0 ? await db.IssueConsumableItems.Find(i => icIds.Contains(i.IssueConsumableId)).ToListAsync() : new();

        var icMap  = ics.ToDictionary(ic => ic.Id);
        var etIds  = ics.Select(ic => ic.EmploymentTypeId).Distinct().ToList();
        var ets    = etIds.Count > 0 ? (await db.EmploymentTypes.Find(e => etIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();
        var empIds = ics.Select(ic => ic.EmployeeId).Distinct().ToList();
        var emps   = empIds.Count > 0 ? (await db.Employees.Find(e => empIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();
        var consIds = items.Select(i => i.ConsumableId).Distinct().ToList();
        var cons   = consIds.Count > 0 ? (await db.Consumables.Find(c => consIds.Contains(c.Id)).ToListAsync()).ToDictionary(c => c.Id) : new();

        var rows = items.Select(i => {
            icMap.TryGetValue(i.IssueConsumableId, out var ic);
            ets.TryGetValue(ic?.EmploymentTypeId ?? 0, out var et);
            emps.TryGetValue(ic?.EmployeeId ?? 0, out var emp);
            cons.TryGetValue(i.ConsumableId, out var c);
            return new ConsumableIssueReportRow
            {
                IssueId = i.IssueConsumableId, IssuedOn = ic?.IssuedOn ?? DateTime.MinValue,
                EmploymentType = et?.Name ?? string.Empty, EmployeeName = emp?.Name ?? string.Empty,
                CpfNo = emp?.CpfNo, ConsumableType = c?.ConsumableType ?? string.Empty,
                ConsumableMake = c?.ConsumableMake ?? string.Empty, ConsumableModel = c?.ConsumableModel ?? string.Empty,
                AllotQty = i.AllotQty
            };
        }).OrderByDescending(r => r.IssuedOn).ToList();
        return ApiResponse<List<ConsumableIssueReportRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<ConsumableAvailabilityRow>>> GetConsumableAvailabilityAsync(ConsumableAvailabilityFilter f)
    {
        var filter = Builders<Consumable>.Filter.Eq(c => c.IsDeleted, false);
        if (f.StoreId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.StoreId, f.StoreId.Value);
        if (f.AssetTypeId.HasValue) filter &= Builders<Consumable>.Filter.Eq(c => c.AssetTypeId, f.AssetTypeId.Value);

        var consumables = await db.Consumables.Find(filter).SortBy(c => c.ConsumableType).ToListAsync();
        var storeIds    = consumables.Select(c => c.StoreId).Distinct().ToList();
        var stores      = storeIds.Count > 0 ? (await db.Stores.Find(s => storeIds.Contains(s.Id)).ToListAsync()).ToDictionary(s => s.Id) : new();

        var rows = consumables.Select(c => {
            stores.TryGetValue(c.StoreId, out var store);
            return new ConsumableAvailabilityRow
            {
                Id = c.Id, ConsumableType = c.ConsumableType, ConsumableMake = c.ConsumableMake,
                ConsumableModel = c.ConsumableModel, StoreName = store?.Name ?? string.Empty,
                StockQty = c.StockQty, LowStockThreshold = c.LowStockThreshold,
                IsLowStock = c.StockQty <= c.LowStockThreshold
            };
        }).ToList();
        return ApiResponse<List<ConsumableAvailabilityRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<PmActivityReportRow>>> GetPmActivityAsync(PmActivityReportFilter f)
    {
        var activities = await db.PmActivities.Find(_ => true).SortByDescending(a => a.PmDoneDate).ToListAsync();

        var pmIds = activities.Select(a => a.PreventiveMaintenanceId).Distinct().ToList();
        var pms   = pmIds.Count > 0 ? (await db.PreventiveMaintenances.Find(pm => pmIds.Contains(pm.Id)).ToListAsync()).ToDictionary(pm => pm.Id) : new();
        var atIds = pms.Values.Select(pm => pm.AssetTypeId).Distinct().ToList();
        var ats   = atIds.Count > 0 ? (await db.AssetTypes.Find(at => atIds.Contains(at.Id)).ToListAsync()).ToDictionary(at => at.Id) : new();
        var empIds = activities.Select(a => a.EmployeeId).Distinct().ToList();
        var emps  = empIds.Count > 0 ? (await db.Employees.Find(e => empIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();

        var filtered = activities.Where(a => {
            pms.TryGetValue(a.PreventiveMaintenanceId, out var pm);
            AssetType? at = null;
            if (pm != null) ats.TryGetValue(pm.AssetTypeId, out at);
            if (f.AssetTypeId.HasValue && at?.Id != f.AssetTypeId) return false;
            if (!string.IsNullOrWhiteSpace(f.Make) && at?.Make != f.Make) return false;
            if (!string.IsNullOrWhiteSpace(f.Model) && at?.Model != f.Model) return false;
            if (!string.IsNullOrWhiteSpace(f.WarrantyStatus) && at?.WarrantyAmcStatus != f.WarrantyStatus) return false;
            if (!string.IsNullOrWhiteSpace(f.Engineer) && !a.PmDoneBy.Contains(f.Engineer, StringComparison.OrdinalIgnoreCase)) return false;
            if (f.PmFrequency.HasValue && pm?.PmScheduleFrequencyMonths != f.PmFrequency) return false;
            return true;
        }).ToList();

        var rows = filtered.Select(a => {
            pms.TryGetValue(a.PreventiveMaintenanceId, out var pm);
            AssetType? at = null;
            if (pm != null) ats.TryGetValue(pm.AssetTypeId, out at);
            emps.TryGetValue(a.EmployeeId, out var emp);
            return new PmActivityReportRow
            {
                AssetTypeName = at?.Name ?? string.Empty, Make = at?.Make ?? string.Empty, Model = at?.Model ?? string.Empty,
                VendorName = at?.VendorName, ContractNo = at?.VendorContractNo ?? string.Empty,
                WarrantyAmcStatus = at?.WarrantyAmcStatus ?? string.Empty, WarrantyAmcEndDate = at?.WarrantyAmcEndDate,
                PmFrequencyMonths = pm?.PmScheduleFrequencyMonths ?? 0,
                EmployeeName = emp?.Name ?? string.Empty, PmDoneBy = a.PmDoneBy, PmDoneDate = a.PmDoneDate
            };
        }).ToList();
        return ApiResponse<List<PmActivityReportRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<AmcWarrantyDueRow>>> GetAmcWarrantyDueAsync(AmcWarrantyFilter f)
    {
        var filter = Builders<AssetType>.Filter.Eq(at => at.IsDeleted, false);
        if (f.AssetTypeId.HasValue) filter &= Builders<AssetType>.Filter.Eq(at => at.Id, f.AssetTypeId.Value);
        if (!string.IsNullOrWhiteSpace(f.Make)) filter &= Builders<AssetType>.Filter.Eq(at => at.Make, f.Make);
        if (!string.IsNullOrWhiteSpace(f.Model)) filter &= Builders<AssetType>.Filter.Eq(at => at.Model, f.Model);
        if (!string.IsNullOrWhiteSpace(f.WarrantyStatus)) filter &= Builders<AssetType>.Filter.Eq(at => at.WarrantyAmcStatus, f.WarrantyStatus);

        var types = await db.AssetTypes.Find(filter).ToListAsync();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var rows = types.Select(at => new AmcWarrantyDueRow
        {
            AssetTypeId = at.Id, AssetTypeName = at.Name, Make = at.Make, Model = at.Model,
            WarrantyAmcStatus = at.WarrantyAmcStatus, WarrantyAmcStartDate = at.WarrantyAmcStartDate,
            WarrantyAmcEndDate = at.WarrantyAmcEndDate, VendorName = at.VendorName, VendorContactNo = at.VendorContactNo,
            DaysRemaining = at.WarrantyAmcEndDate.HasValue ? at.WarrantyAmcEndDate.Value.DayNumber - today.DayNumber : int.MaxValue
        }).OrderBy(r => r.WarrantyAmcEndDate).ToList();
        return ApiResponse<List<AmcWarrantyDueRow>>.Ok(rows);
    }

    public async Task<ApiResponse<List<BuybackReportRow>>> GetBuybackAsync(BuybackFilter f)
    {
        var filter = Builders<AssetType>.Filter.And(
            Builders<AssetType>.Filter.Eq(at => at.IsDeleted, false),
            Builders<AssetType>.Filter.Ne(at => at.ProductiveLife, null),
            Builders<AssetType>.Filter.Ne(at => at.ProductiveLife, string.Empty),
            Builders<AssetType>.Filter.Ne(at => at.WarrantyAmcStartDate, null));
        if (f.AssetTypeId.HasValue) filter &= Builders<AssetType>.Filter.Eq(at => at.Id, f.AssetTypeId.Value);
        if (!string.IsNullOrWhiteSpace(f.Make)) filter &= Builders<AssetType>.Filter.Eq(at => at.Make, f.Make);
        if (!string.IsNullOrWhiteSpace(f.Model)) filter &= Builders<AssetType>.Filter.Eq(at => at.Model, f.Model);

        var types   = await db.AssetTypes.Find(filter).ToListAsync();
        var today   = DateOnly.FromDateTime(DateTime.UtcNow);
        var expired = types.Where(at => {
            if (!int.TryParse(at.ProductiveLife, out var years)) return false;
            return at.WarrantyAmcStartDate!.Value.AddYears(years) <= today;
        }).ToList();

        var expiredIds = expired.Select(at => at.Id).ToList();
        var allAssets  = expiredIds.Count > 0 ? await db.Assets.Find(a => expiredIds.Contains(a.AssetTypeId) && !a.IsDeleted).ToListAsync() : new();
        var countMap   = allAssets.GroupBy(a => a.AssetTypeId).ToDictionary(g => g.Key, g => g.Count());

        var rows = expired.Select(at => {
            int.TryParse(at.ProductiveLife, out var years);
            return new BuybackReportRow
            {
                AssetTypeId = at.Id, AssetTypeName = at.Name, Make = at.Make, Model = at.Model,
                ProductiveLife = at.ProductiveLife, WarrantyAmcStartDate = at.WarrantyAmcStartDate,
                ExpiredOn = at.WarrantyAmcStartDate!.Value.AddYears(years),
                TotalAssets = countMap.TryGetValue(at.Id, out var cnt) ? cnt : 0
            };
        }).OrderBy(r => r.AssetTypeName).ToList();
        return ApiResponse<List<BuybackReportRow>>.Ok(rows);
    }

    public byte[] ExportToExcel<T>(List<T> rows, string sheetName)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add(sheetName);
        if (rows.Count == 0) { using var ms0 = new MemoryStream(); wb.SaveAs(ms0); return ms0.ToArray(); }

        var props = typeof(T).GetProperties();
        for (int col = 0; col < props.Length; col++)
            ws.Cell(1, col + 1).Value = props[col].Name;

        for (int row = 0; row < rows.Count; row++)
            for (int col = 0; col < props.Length; col++)
            {
                var val = props[col].GetValue(rows[row]);
                ws.Cell(row + 2, col + 1).Value = val switch
                {
                    null      => string.Empty,
                    bool b    => b ? "Yes" : "No",
                    DateTime dt => dt.ToString("yyyy-MM-dd HH:mm"),
                    DateOnly d  => d.ToString("yyyy-MM-dd"),
                    _           => val.ToString() ?? string.Empty
                };
            }

        ws.Row(1).Style.Font.Bold = true;
        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private async Task<(Dictionary<int, EmploymentType>, Dictionary<int, Department>, Dictionary<int, Location>, Dictionary<int, SubLocation>)>
        LoadEmployeeLookupMapsAsync(List<Employee> emps)
    {
        var etIds   = emps.Select(e => e.EmploymentTypeId).Distinct().ToList();
        var deptIds = emps.Where(e => e.DepartmentId.HasValue).Select(e => e.DepartmentId!.Value).Distinct().ToList();
        var locIds  = emps.Where(e => e.LocationId.HasValue).Select(e => e.LocationId!.Value).Distinct().ToList();
        var subIds  = emps.Where(e => e.SubLocationId.HasValue).Select(e => e.SubLocationId!.Value).Distinct().ToList();

        var etMap   = etIds.Count > 0 ? (await db.EmploymentTypes.Find(e => etIds.Contains(e.Id)).ToListAsync()).ToDictionary(e => e.Id) : new();
        var deptMap = deptIds.Count > 0 ? (await db.Departments.Find(d => deptIds.Contains(d.Id)).ToListAsync()).ToDictionary(d => d.Id) : new();
        var locMap  = locIds.Count > 0 ? (await db.Locations.Find(l => locIds.Contains(l.Id)).ToListAsync()).ToDictionary(l => l.Id) : new();
        var subMap  = subIds.Count > 0 ? (await db.SubLocations.Find(s => subIds.Contains(s.Id)).ToListAsync()).ToDictionary(s => s.Id) : new();
        return (etMap, deptMap, locMap, subMap);
    }
}
