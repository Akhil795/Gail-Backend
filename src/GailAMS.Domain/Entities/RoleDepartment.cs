namespace GailAMS.Domain.Entities;

public class RoleDepartment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int RoleId { get; set; }
    public int DepartmentId { get; set; }
}
