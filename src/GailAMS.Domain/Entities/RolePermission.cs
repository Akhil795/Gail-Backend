namespace GailAMS.Domain.Entities;

public class RolePermission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
}
