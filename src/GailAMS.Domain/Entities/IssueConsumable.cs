namespace GailAMS.Domain.Entities;

public class IssueConsumable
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
    public ICollection<IssueConsumableItem> Items { get; set; } = new List<IssueConsumableItem>();
}
