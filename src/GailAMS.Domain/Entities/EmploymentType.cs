namespace GailAMS.Domain.Entities;

public class EmploymentType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<IssueAsset> IssueAssets { get; set; } = new List<IssueAsset>();
    public ICollection<ReturnAsset> ReturnAssets { get; set; } = new List<ReturnAsset>();
    public ICollection<IssueConsumable> IssueConsumables { get; set; } = new List<IssueConsumable>();
}
