namespace GailAMS.Domain.Entities;

public class Consumable
{
    public int Id { get; set; }
    public int? AssetTypeId { get; set; }
    public int StoreId { get; set; }
    public string ConsumableType { get; set; } = string.Empty;
    public string ConsumableMake { get; set; } = string.Empty;
    public string ConsumableModel { get; set; } = string.Empty;
    public string? ContractNo { get; set; }
    public string WarrantyStatus { get; set; } = "Not Available";
    public DateOnly? WarrantyStartDate { get; set; }
    public DateOnly? WarrantyEndDate { get; set; }
    public string? VendorName { get; set; }
    public string? VendorAddress { get; set; }
    public string? VendorEmail { get; set; }
    public string? VendorContactNo { get; set; }
    public int ContractQty { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public string? Purchased { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public AssetType? AssetType { get; set; }
    public Store Store { get; set; } = null!;
    public ICollection<IssueConsumableItem> IssueConsumableItems { get; set; } = new List<IssueConsumableItem>();
}
