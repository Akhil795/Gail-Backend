namespace GailAMS.Domain.Entities;

public class IssueAssetItem
{
    public int Id { get; set; }
    public int IssueAssetId { get; set; }
    public int AssetId { get; set; }
    public string StandbyReplacement { get; set; } = "None";   // Standby | Replacement | None
    public bool IsCommon { get; set; }
    public string? Remarks { get; set; }
    public bool IsReturned { get; set; }

    public IssueAsset IssueAsset { get; set; } = null!;
    public Asset Asset { get; set; } = null!;
    public ICollection<ReturnAssetItem> ReturnAssetItems { get; set; } = new List<ReturnAssetItem>();
}
