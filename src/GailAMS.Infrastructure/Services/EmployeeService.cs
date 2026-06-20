using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Employee;
using GailAMS.Application.Interfaces;
using GailAMS.Domain.Entities;
using GailAMS.Infrastructure.Data;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Services;

public class EmployeeService(MongoDbContext db) : IEmployeeService
{
    private static EmployeeDto ToDto(Employee e, EmploymentType? et, Department? dept, Location? loc, SubLocation? sub, Employee? hod) => new()
    {
        Id = e.Id, EmploymentTypeId = e.EmploymentTypeId, EmploymentType = et?.Name ?? string.Empty,
        CpfNo = e.CpfNo, Name = e.Name, ContactNo = e.ContactNo, Email = e.Email, Designation = e.Designation,
        DepartmentId = e.DepartmentId, Department = dept?.Name, Grade = e.Grade,
        DateOfBirth = e.DateOfBirth, JoiningDate = e.JoiningDate, TerminationDate = e.TerminationDate,
        LocationId = e.LocationId, Location = loc?.Name, SubLocationId = e.SubLocationId,
        SubLocation = sub?.Name, HodEmployeeId = e.HodEmployeeId,
        HodName = hod?.Name, HodCpfNo = hod?.CpfNo, CreatedAt = e.CreatedAt
    };

    public async Task<ApiResponse<List<EmployeeDto>>> GetAllAsync(PagedRequest req, int? employmentTypeId, int? locationId, int? subLocationId, int? departmentId, string? grade)
    {
        var filter = Builders<Employee>.Filter.Eq(e => e.IsDeleted, false);
        if (employmentTypeId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.EmploymentTypeId, employmentTypeId.Value);
        if (locationId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.LocationId, locationId.Value);
        if (subLocationId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.SubLocationId, subLocationId.Value);
        if (departmentId.HasValue) filter &= Builders<Employee>.Filter.Eq(e => e.DepartmentId, departmentId.Value);
        if (!string.IsNullOrWhiteSpace(grade)) filter &= Builders<Employee>.Filter.Eq(e => e.Grade, grade);
        if (!string.IsNullOrWhiteSpace(req.Q))
            filter &= Builders<Employee>.Filter.Or(
                Builders<Employee>.Filter.Regex(e => e.Name, new BsonRegularExpression(req.Q, "i")),
                Builders<Employee>.Filter.Regex(e => e.CpfNo, new BsonRegularExpression(req.Q, "i")));

        var total = (int)await db.Employees.CountDocumentsAsync(filter);
        var emps  = await db.Employees.Find(filter)
            .SortBy(e => e.Name).Skip((req.Page - 1) * req.PageSize).Limit(req.PageSize).ToListAsync();

        var dtos = await Task.WhenAll(emps.Select(BuildEmployeeDtoAsync));
        return ApiResponse<List<EmployeeDto>>.OkPaged(dtos.ToList(), req.Page, req.PageSize, total);
    }

    public async Task<ApiResponse<EmployeeDto>> GetByIdAsync(int id)
    {
        var emp = await db.Employees.Find(e => e.Id == id && !e.IsDeleted).FirstOrDefaultAsync()
            ?? throw new KeyNotFoundException("Employee not found.");
        return ApiResponse<EmployeeDto>.Ok(await BuildEmployeeDtoAsync(emp));
    }

    public async Task<ApiResponse<List<EmployeeSearchDto>>> SearchAsync(string q)
    {
        var filter = Builders<Employee>.Filter.And(
            Builders<Employee>.Filter.Eq(e => e.IsDeleted, false),
            Builders<Employee>.Filter.Or(
                Builders<Employee>.Filter.Regex(e => e.Name, new BsonRegularExpression(q, "i")),
                Builders<Employee>.Filter.Regex(e => e.CpfNo, new BsonRegularExpression(q, "i"))));
        var emps = await db.Employees.Find(filter).SortBy(e => e.Name).Limit(20).ToListAsync();

        var etIds   = emps.Select(e => e.EmploymentTypeId).Distinct().ToList();
        var ets     = etIds.Count > 0 ? (await db.EmploymentTypes.Find(et => etIds.Contains(et.Id)).ToListAsync()).ToDictionary(et => et.Id) : new();
        var deptIds = emps.Where(e => e.DepartmentId.HasValue).Select(e => e.DepartmentId!.Value).Distinct().ToList();
        var depts   = deptIds.Count > 0 ? (await db.Departments.Find(d => deptIds.Contains(d.Id)).ToListAsync()).ToDictionary(d => d.Id) : new();

        return ApiResponse<List<EmployeeSearchDto>>.Ok(emps.Select(e => new EmployeeSearchDto
        {
            Id = e.Id, Name = e.Name, CpfNo = e.CpfNo,
            EmploymentType = ets.TryGetValue(e.EmploymentTypeId, out var et) ? et.Name : string.Empty,
            Designation = e.Designation,
            Department = e.DepartmentId.HasValue && depts.TryGetValue(e.DepartmentId.Value, out var d) ? d.Name : null
        }).ToList());
    }

    public async Task<ApiResponse<EmployeeDto>> CreateAsync(CreateEmployeeRequest req)
    {
        var emp = new Employee
        {
            Id = await db.GetNextIdAsync("employees"),
            EmploymentTypeId = req.EmploymentTypeId, CpfNo = req.CpfNo, Name = req.Name,
            ContactNo = req.ContactNo, Email = req.Email, Designation = req.Designation,
            DepartmentId = req.DepartmentId, Grade = req.Grade, DateOfBirth = req.DateOfBirth,
            JoiningDate = req.JoiningDate, TerminationDate = req.TerminationDate,
            LocationId = req.LocationId, SubLocationId = req.SubLocationId, HodEmployeeId = req.HodEmployeeId,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };
        await db.Employees.InsertOneAsync(emp);
        return ApiResponse<EmployeeDto>.Ok(await BuildEmployeeDtoAsync(emp), "Employee created.");
    }

    public async Task<ApiResponse<EmployeeDto>> UpdateAsync(int id, UpdateEmployeeRequest req)
    {
        var exists = await db.Employees.Find(e => e.Id == id && !e.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Employee not found.");
        var update = Builders<Employee>.Update
            .Set(e => e.EmploymentTypeId, req.EmploymentTypeId).Set(e => e.CpfNo, req.CpfNo).Set(e => e.Name, req.Name)
            .Set(e => e.ContactNo, req.ContactNo).Set(e => e.Email, req.Email).Set(e => e.Designation, req.Designation)
            .Set(e => e.DepartmentId, req.DepartmentId).Set(e => e.Grade, req.Grade)
            .Set(e => e.DateOfBirth, req.DateOfBirth).Set(e => e.JoiningDate, req.JoiningDate)
            .Set(e => e.TerminationDate, req.TerminationDate).Set(e => e.LocationId, req.LocationId)
            .Set(e => e.SubLocationId, req.SubLocationId).Set(e => e.HodEmployeeId, req.HodEmployeeId)
            .Set(e => e.UpdatedAt, DateTime.UtcNow);
        await db.Employees.UpdateOneAsync(e => e.Id == id, update);
        var emp = await db.Employees.Find(e => e.Id == id).FirstAsync();
        return ApiResponse<EmployeeDto>.Ok(await BuildEmployeeDtoAsync(emp), "Employee updated.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var exists = await db.Employees.Find(e => e.Id == id && !e.IsDeleted).AnyAsync();
        if (!exists) throw new KeyNotFoundException("Employee not found.");
        var update = Builders<Employee>.Update.Set(e => e.IsDeleted, true).Set(e => e.UpdatedAt, DateTime.UtcNow);
        await db.Employees.UpdateOneAsync(e => e.Id == id, update);
        return ApiResponse<bool>.Ok(true, "Employee deleted.");
    }

    private async Task<EmployeeDto> BuildEmployeeDtoAsync(Employee e)
    {
        var et   = await db.EmploymentTypes.Find(x => x.Id == e.EmploymentTypeId).FirstOrDefaultAsync();
        var dept = e.DepartmentId.HasValue ? await db.Departments.Find(d => d.Id == e.DepartmentId.Value).FirstOrDefaultAsync() : null;
        var loc  = e.LocationId.HasValue ? await db.Locations.Find(l => l.Id == e.LocationId.Value).FirstOrDefaultAsync() : null;
        var sub  = e.SubLocationId.HasValue ? await db.SubLocations.Find(s => s.Id == e.SubLocationId.Value).FirstOrDefaultAsync() : null;
        var hod  = e.HodEmployeeId.HasValue ? await db.Employees.Find(x => x.Id == e.HodEmployeeId.Value).FirstOrDefaultAsync() : null;
        return ToDto(e, et, dept, loc, sub, hod);
    }
}
