namespace GailAMS.Application.DTOs.Admin;

public class PermissionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Module { get; set; }
}
