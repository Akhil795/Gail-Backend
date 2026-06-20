namespace GailAMS.Domain.Entities;

public class AssetType
{
    public int Id { get; set; }
    public string? ImagePath { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? OtherInfo { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Specification { get; set; }
    public string WarrantyAmcStatus { get; set; } = "Not Available";   // Warranty | AMC | Not Available
    public DateOnly? WarrantyAmcStartDate { get; set; }
    public DateOnly? WarrantyAmcEndDate { get; set; }
    public string? VendorName { get; set; }
    public string? VendorAddress { get; set; }
    public string VendorContractNo { get; set; } = string.Empty;
    public string? VendorEmail { get; set; }
    public string VendorContactNo { get; set; } = string.Empty;
    public string Purchased { get; set; } = "Yes";                     // Yes | No
    public decimal? UnitPurchasedValue { get; set; }
    public string ProductiveLife { get; set; } = string.Empty;         // e.g. "4 Years"
    public string? DocumentPath { get; set; }
    public string? DocumentRemarks { get; set; }
    public string? Remarks { get; set; }
    public int? LocationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Location? Location { get; set; }
    public ICollection<Asset> Assets { get; set; } = new List<Asset>();
    public ICollection<Consumable> Consumables { get; set; } = new List<Consumable>();
    public ICollection<PreventiveMaintenance> PreventiveMaintenances { get; set; } = new List<PreventiveMaintenance>();
}
