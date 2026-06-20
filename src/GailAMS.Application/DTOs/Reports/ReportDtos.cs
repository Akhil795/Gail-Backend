namespace GailAMS.Application.DTOs.Reports;

public class UserReportRow
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Department { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class EmployeeReportRow
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public string? Grade { get; set; }
    public string? Location { get; set; }
    public string? SubLocation { get; set; }
    public string? ContactNo { get; set; }
    public string? Email { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public DateOnly? JoiningDate { get; set; }
    public DateOnly? TerminationDate { get; set; }
}

public class AssetReportRow
{
    public int Id { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string? SapAssetId { get; set; }
    public string? BarcodeId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string WarrantyAmcStatus { get; set; } = string.Empty;
    public DateOnly? WarrantyAmcEndDate { get; set; }
    public string? Acquisition { get; set; }
    public DateTime CreatedAt { get; set; }
    // Populated when status = Issued
    public string? IssuedToEmployee { get; set; }
    public string? IssuedToCpfNo { get; set; }
    public DateTime? IssuedOn { get; set; }
}

public class AssetTransferRow
{
    public int AssetId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string? BarcodeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public DateTime IssuedOn { get; set; }
    public DateTime? ReturnedOn { get; set; }
    public string TransferType { get; set; } = string.Empty; // Issue / Return
}

public class IssueAssetReportRow
{
    public int IssueId { get; set; }
    public DateTime IssuedOn { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string? Department { get; set; }
    public string? Location { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string? BarcodeId { get; set; }
    public bool IsReturned { get; set; }
}

public class ConsumableReportRow
{
    public int Id { get; set; }
    public string ConsumableType { get; set; } = string.Empty;
    public string ConsumableMake { get; set; } = string.Empty;
    public string ConsumableModel { get; set; } = string.Empty;
    public string? AssetTypeName { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public int ContractQty { get; set; }
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public bool IsLowStock { get; set; }
    public string WarrantyStatus { get; set; } = string.Empty;
}

public class ConsumableIssueReportRow
{
    public int IssueId { get; set; }
    public DateTime IssuedOn { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string ConsumableType { get; set; } = string.Empty;
    public string ConsumableMake { get; set; } = string.Empty;
    public string ConsumableModel { get; set; } = string.Empty;
    public int AllotQty { get; set; }
}

public class ConsumableAvailabilityRow
{
    public int Id { get; set; }
    public string ConsumableType { get; set; } = string.Empty;
    public string ConsumableMake { get; set; } = string.Empty;
    public string ConsumableModel { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public int StockQty { get; set; }
    public int LowStockThreshold { get; set; }
    public bool IsLowStock { get; set; }
}

public class PmActivityReportRow
{
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? VendorName { get; set; }
    public string ContractNo { get; set; } = string.Empty;
    public string WarrantyAmcStatus { get; set; } = string.Empty;
    public DateOnly? WarrantyAmcEndDate { get; set; }
    public int PmFrequencyMonths { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string PmDoneBy { get; set; } = string.Empty;
    public DateTime PmDoneDate { get; set; }
}

public class AmcWarrantyDueRow
{
    public int AssetTypeId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string WarrantyAmcStatus { get; set; } = string.Empty;
    public DateOnly? WarrantyAmcStartDate { get; set; }
    public DateOnly? WarrantyAmcEndDate { get; set; }
    public int DaysRemaining { get; set; }
    public string? VendorName { get; set; }
    public string? VendorContactNo { get; set; }
}

public class BuybackReportRow
{
    public int AssetTypeId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ProductiveLife { get; set; } = string.Empty;
    public DateOnly? WarrantyAmcStartDate { get; set; }
    public DateOnly? ExpiredOn { get; set; }
    public int TotalAssets { get; set; }
}

// Filter request objects
public class UserReportFilter { public int? LocationId { get; set; } public int? DepartmentId { get; set; } }
public class EmployeeReportFilter
{
    public int? EmploymentTypeId { get; set; } public int? LocationId { get; set; } public int? SubLocationId { get; set; }
    public string? Grade { get; set; } public int? DepartmentId { get; set; } public string? Designation { get; set; }
    public DateTime? JoiningFrom { get; set; } public DateTime? JoiningTo { get; set; }
    public DateTime? DobFrom { get; set; } public DateTime? DobTo { get; set; }
    public string ReportType { get; set; } = "Detail";
}
public class AssetReportFilter
{
    public int? AssetTypeId { get; set; } public string? Make { get; set; } public string? Model { get; set; }
    public string? WarrantyStatus { get; set; } public int? StoreId { get; set; } public int? LocationId { get; set; }
    public string? Allocation { get; set; } public string ReportType { get; set; } = "Detail";
}
public class AssetTransferFilter { public int? EmployeeId { get; set; } public int? AssetTypeId { get; set; } public DateTime? FromDate { get; set; } public DateTime? ToDate { get; set; } }
public class IssueAssetReportFilter { public int? EmploymentTypeId { get; set; } public int? EmployeeId { get; set; } public int? AssetTypeId { get; set; } public DateTime? FromDate { get; set; } public DateTime? ToDate { get; set; } }
public class ConsumableReportFilter { public int? AssetTypeId { get; set; } public string? Make { get; set; } public string? Model { get; set; } public int? StoreId { get; set; } }
public class ConsumableIssueReportFilter { public int? EmploymentTypeId { get; set; } public int? EmployeeId { get; set; } public DateTime? FromDate { get; set; } public DateTime? ToDate { get; set; } }
public class ConsumableAvailabilityFilter { public int? StoreId { get; set; } public int? AssetTypeId { get; set; } }
public class PmActivityReportFilter
{
    public int? AssetTypeId { get; set; } public string? Make { get; set; } public string? Model { get; set; }
    public string? WarrantyStatus { get; set; } public string? SerialNo { get; set; } public string? BarcodeId { get; set; }
    public string? SapAssetId { get; set; } public int? StoreId { get; set; } public int? PmFrequency { get; set; } public string? Engineer { get; set; }
}
public class AmcWarrantyFilter { public int? AssetTypeId { get; set; } public string? Make { get; set; } public string? Model { get; set; } public string? WarrantyStatus { get; set; } }
public class BuybackFilter { public int? AssetTypeId { get; set; } public string? Make { get; set; } public string? Model { get; set; } }
