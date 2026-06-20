namespace GailAMS.Application.DTOs.Admin;

public record CreateDepartmentRequest(string Name);
public record UpdateDepartmentRequest(string Name);

public class DepartmentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
