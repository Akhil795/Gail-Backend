namespace GailAMS.Application.DTOs.Consumable;

// ── Consumable ────────────────────────────────────────────────────────────────
public class CreateConsumableRequest
{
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
}
public class UpdateConsumableRequest : CreateConsumableRequest { }

public class ConsumableDto
{
    public int Id { get; set; }
    public int? AssetTypeId { get; set; }
    public string? AssetTypeName { get; set; }
    public string? AssetMake { get; set; }
    public string? AssetModel { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string ConsumableType { get; set; } = string.Empty;
    public string ConsumableMake { get; set; } = string.Empty;
    public string ConsumableModel { get; set; } = string.Empty;
    public string? ContractNo { get; set; }
    public string WarrantyStatus { get; set; } = string.Empty;
    public DateOnly? WarrantyStartDate { get; set; }
    public DateOnly? WarrantyEndDate { get; set; }
    public string? VendorName { get; set; }
    public string? VendorContactNo { get; set; }
    public int ContractQty { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public bool IsLowStock { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── IssueConsumable ───────────────────────────────────────────────────────────
public class IssueConsumableItemRequest
{
    public int ConsumableId { get; set; }
    public int AllotQty { get; set; }
    public string? ConsumableSn { get; set; }
    public string? Remarks { get; set; }
}

public class CreateIssueConsumableRequest
{
    public int EmploymentTypeId { get; set; }
    public int EmployeeId { get; set; }
    public int? HodEmployeeId { get; set; }
    public List<IssueConsumableItemRequest> Items { get; set; } = new();
}

public class IssueConsumableItemDto
{
    public int Id { get; set; }
    public int ConsumableId { get; set; }
    public string ConsumableType { get; set; } = string.Empty;
    public string ConsumableMake { get; set; } = string.Empty;
    public string ConsumableModel { get; set; } = string.Empty;
    public string? AssetTypeName { get; set; }
    public string? AssetMake { get; set; }
    public string? AssetModel { get; set; }
    public int AllotQty { get; set; }
    public string? ConsumableSn { get; set; }
    public string? Remarks { get; set; }
}

public class IssueConsumableDto
{
    public int Id { get; set; }
    public DateTime IssuedOn { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string? HodCpfNo { get; set; }
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public string? Location { get; set; }
    public string? SubLocation { get; set; }
    public string? RequisitionFilePath { get; set; }
    public string? ReceiptFilePath { get; set; }
    public List<IssueConsumableItemDto> Items { get; set; } = new();
}
