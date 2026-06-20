namespace GailAMS.Domain.Entities;

public class PreventiveMaintenance
{
    public int Id { get; set; }
    public int AssetTypeId { get; set; }
    public int PmScheduleFrequencyMonths { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public AssetType AssetType { get; set; } = null!;
    public ICollection<PmActivity> PmActivities { get; set; } = new List<PmActivity>();
}
