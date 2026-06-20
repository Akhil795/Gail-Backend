namespace GailAMS.Domain.Entities;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<RoleDepartment> RoleDepartments { get; set; } = new List<RoleDepartment>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
