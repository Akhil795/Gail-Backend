namespace GailAMS.Domain.Entities;

public class IssueAsset
{
    public int Id { get; set; }
    public DateTime IssuedOn { get; set; }
    public int EmploymentTypeId { get; set; }
    public int EmployeeId { get; set; }
    public int? HodEmployeeId { get; set; }
    public string? RequisitionFilePath { get; set; }
    public string? ReceiptFilePath { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public EmploymentType EmploymentType { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public Employee? HodEmployee { get; set; }
    public User? CreatedByUser { get; set; }
    public ICollection<IssueAssetItem> Items { get; set; } = new List<IssueAssetItem>();
}
