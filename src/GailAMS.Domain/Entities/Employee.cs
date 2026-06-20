namespace GailAMS.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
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
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public EmploymentType EmploymentType { get; set; } = null!;
    public Department? Department { get; set; }
    public Location? Location { get; set; }
    public SubLocation? SubLocation { get; set; }
    public Employee? HodEmployee { get; set; }

    public ICollection<IssueAsset> IssueAssets { get; set; } = new List<IssueAsset>();
    public ICollection<ReturnAsset> ReturnAssets { get; set; } = new List<ReturnAsset>();
    public ICollection<IssueConsumable> IssueConsumables { get; set; } = new List<IssueConsumable>();
    public ICollection<PmActivity> PmActivities { get; set; } = new List<PmActivity>();
}
