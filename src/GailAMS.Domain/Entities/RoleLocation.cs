namespace GailAMS.Domain.Entities;

public class RoleLocation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int RoleId { get; set; }
    public int LocationId { get; set; }
}
