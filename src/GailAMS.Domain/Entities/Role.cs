namespace GailAMS.Domain.Entities;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<RoleDepartment> RoleDepartments { get; set; } = new List<RoleDepartment>();
    public ICollection<RoleLocation> RoleLocations { get; set; } = new List<RoleLocation>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public ICollection<User> Users { get; set; } = new List<User>();
}
