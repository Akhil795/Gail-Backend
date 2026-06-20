namespace GailAMS.Application.DTOs.Employee;

// ── EmploymentType ────────────────────────────────────────────────────────────
public record CreateEmploymentTypeRequest(string Name);
public record UpdateEmploymentTypeRequest(string Name);

public class EmploymentTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// ── Employee ──────────────────────────────────────────────────────────────────
public class CreateEmployeeRequest
{
    public int EmploymentTypeId { get; set; }
    public string? CpfNo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactNo { get; set; }
    public string? Email { get; set; }
    public string? Designation { get; set; }
    public int? DepartmentId { get; set; }
    public string? Grade { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public DateOnly? TerminationDate { get; set; }
    public int? LocationId { get; set; }
    public int? SubLocationId { get; set; }
    public int? HodEmployeeId { get; set; }
}
public class UpdateEmployeeRequest : CreateEmployeeRequest { }

public class EmployeeDto
{
    public int Id { get; set; }
    public int EmploymentTypeId { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactNo { get; set; }
    public string? Email { get; set; }
    public string? Designation { get; set; }
    public int? DepartmentId { get; set; }
    public string? Department { get; set; }
    public string? Grade { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public DateOnly? TerminationDate { get; set; }
    public int? LocationId { get; set; }
    public string? Location { get; set; }
    public int? SubLocationId { get; set; }
    public string? SubLocation { get; set; }
    public int? HodEmployeeId { get; set; }
    public string? HodName { get; set; }
    public string? HodCpfNo { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class EmployeeSearchDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string? Designation { get; set; }
    public string? Department { get; set; }
}
