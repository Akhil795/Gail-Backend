namespace GailAMS.Domain.Entities;

public class ReturnAssetItem
{
    public int Id { get; set; }
    public int ReturnAssetId { get; set; }
    public int IssueAssetItemId { get; set; }
    public int AssetId { get; set; }
    public string? Remarks { get; set; }

    public ReturnAsset ReturnAsset { get; set; } = null!;
    public IssueAssetItem IssueAssetItem { get; set; } = null!;
    public Asset Asset { get; set; } = null!;
}
