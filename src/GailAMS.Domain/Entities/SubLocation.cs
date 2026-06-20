namespace GailAMS.Domain.Entities;

public class SubLocation
{
    public int Id { get; set; }
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Location Location { get; set; } = null!;
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
