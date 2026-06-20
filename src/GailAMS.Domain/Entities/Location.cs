namespace GailAMS.Domain.Entities;

public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int? StoreId { get; set; }
    public string? GstNo { get; set; }
    public string PlantCode { get; set; } = string.Empty;
    public string? GlCode { get; set; }
    public string? ContactPerson { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Store? Store { get; set; }
    public ICollection<SubLocation> SubLocations { get; set; } = new List<SubLocation>();
    public ICollection<RoleLocation> RoleLocations { get; set; } = new List<RoleLocation>();
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<AssetType> AssetTypes { get; set; } = new List<AssetType>();
}
