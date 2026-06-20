namespace GailAMS.Domain.Entities;

public class Asset
{
    public int Id { get; set; }
    public string? AssetImagePath { get; set; }
    public string? SerialNoImagePath { get; set; }
    public string? QrCodeImagePath { get; set; }
    public int AssetTypeId { get; set; }
    public int StoreId { get; set; }
    public string SerialNo { get; set; } = string.Empty;
    public string CompanyCode { get; set; } = string.Empty;
    public string CapitalizedPlantCode { get; set; } = string.Empty;
    public string SapAssetId { get; set; } = string.Empty;
    public string? BarcodeId { get; set; }
    public string? Acquisition { get; set; }
    public string? Remarks { get; set; }
    public string Status { get; set; } = "Available";   // Available | Issued | Returned | Buyback | Disposed
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public AssetType AssetType { get; set; } = null!;
    public Store Store { get; set; } = null!;
    public ICollection<IssueAssetItem> IssueAssetItems { get; set; } = new List<IssueAssetItem>();
    public ICollection<ReturnAssetItem> ReturnAssetItems { get; set; } = new List<ReturnAssetItem>();
}
