namespace GailAMS.Application.DTOs.Admin;

public class CreateRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public List<int> DepartmentIds { get; set; } = new();
    public List<int> LocationIds { get; set; } = new();
}

public class UpdateRoleRequest
{
    public string Name { get; set; } = string.Empty;
    public List<int> DepartmentIds { get; set; } = new();
    public List<int> LocationIds { get; set; } = new();
}

public class SetRolePermissionsRequest
{
    public List<int> PermissionIds { get; set; } = new();
}

public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<string> Departments { get; set; } = new();
    public List<string> Locations { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class RoleDetailDto : RoleDto
{
    public List<PermissionDto> Permissions { get; set; } = new();
}
