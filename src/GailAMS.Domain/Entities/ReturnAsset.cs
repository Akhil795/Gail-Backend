namespace GailAMS.Domain.Entities;

public class ReturnAsset
{
    public int Id { get; set; }
    public DateTime ReturnedOn { get; set; }
    public int EmploymentTypeId { get; set; }
    public int EmployeeId { get; set; }
    public int? HodEmployeeId { get; set; }
    public string? ReturnReceiptFilePath { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public EmploymentType EmploymentType { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public Employee? HodEmployee { get; set; }
    public User? CreatedByUser { get; set; }
    public ICollection<ReturnAssetItem> Items { get; set; } = new List<ReturnAssetItem>();
}
