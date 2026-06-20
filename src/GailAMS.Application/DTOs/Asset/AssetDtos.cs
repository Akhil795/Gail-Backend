namespace GailAMS.Application.DTOs.Asset;

// ── AssetType ─────────────────────────────────────────────────────────────────
public class CreateAssetTypeRequest
{
    public string Name { get; set; } = string.Empty;
    public string? OtherInfo { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Specification { get; set; }
    public string WarrantyAmcStatus { get; set; } = "Not Available";
    public DateOnly? WarrantyAmcStartDate { get; set; }
    public DateOnly? WarrantyAmcEndDate { get; set; }
    public string? VendorName { get; set; }
    public string? VendorAddress { get; set; }
    public string VendorContractNo { get; set; } = string.Empty;
    public string? VendorEmail { get; set; }
    public string VendorContactNo { get; set; } = string.Empty;
    public string Purchased { get; set; } = "Yes";
    public decimal? UnitPurchasedValue { get; set; }
    public string ProductiveLife { get; set; } = string.Empty;
    public string? DocumentRemarks { get; set; }
    public string? Remarks { get; set; }
    public int? LocationId { get; set; }
}
public class UpdateAssetTypeRequest : CreateAssetTypeRequest { }

public class AssetTypeDto
{
    public int Id { get; set; }
    public string? ImagePath { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? OtherInfo { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Specification { get; set; }
    public string WarrantyAmcStatus { get; set; } = string.Empty;
    public DateOnly? WarrantyAmcStartDate { get; set; }
    public DateOnly? WarrantyAmcEndDate { get; set; }
    public string? VendorName { get; set; }
    public string? VendorAddress { get; set; }
    public string VendorContractNo { get; set; } = string.Empty;
    public string? VendorEmail { get; set; }
    public string VendorContactNo { get; set; } = string.Empty;
    public string Purchased { get; set; } = string.Empty;
    public decimal? UnitPurchasedValue { get; set; }
    public string ProductiveLife { get; set; } = string.Empty;
    public string? DocumentPath { get; set; }
    public string? DocumentRemarks { get; set; }
    public string? Remarks { get; set; }
    public int? LocationId { get; set; }
    public string? LocationName { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── Asset ─────────────────────────────────────────────────────────────────────
public class CreateAssetRequest
{
    public int AssetTypeId { get; set; }
    public int StoreId { get; set; }
    public string SerialNo { get; set; } = string.Empty;
    public string CompanyCode { get; set; } = string.Empty;
    public string CapitalizedPlantCode { get; set; } = string.Empty;
    public string SapAssetId { get; set; } = string.Empty;
    public string? Acquisition { get; set; }
    public string? Remarks { get; set; }
}
public class UpdateAssetRequest : CreateAssetRequest { }

public class AssetDto
{
    public int Id { get; set; }
    public string? AssetImagePath { get; set; }
    public string? SerialNoImagePath { get; set; }
    public int AssetTypeId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string CompanyCode { get; set; } = string.Empty;
    public string CapitalizedPlantCode { get; set; } = string.Empty;
    public string SapAssetId { get; set; } = string.Empty;
    public string? BarcodeId { get; set; }
    public string? Acquisition { get; set; }
    public string? Remarks { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

// ── IssueAsset ────────────────────────────────────────────────────────────────
public class IssueAssetItemRequest
{
    public int AssetId { get; set; }
    public string StandbyReplacement { get; set; } = "None";
    public bool IsCommon { get; set; }
    public string? Remarks { get; set; }
}

public class CreateIssueAssetRequest
{
    public int EmploymentTypeId { get; set; }
    public int EmployeeId { get; set; }
    public int? HodEmployeeId { get; set; }
    public List<IssueAssetItemRequest> Items { get; set; } = new();
}

public class IssueAssetItemDto
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string? BarcodeId { get; set; }
    public string? SapAssetId { get; set; }
    public string StandbyReplacement { get; set; } = string.Empty;
    public bool IsCommon { get; set; }
    public string? Remarks { get; set; }
    public bool IsReturned { get; set; }
}

public class IssueAssetDto
{
    public int Id { get; set; }
    public DateTime IssuedOn { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string? HodCpfNo { get; set; }
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public string? Location { get; set; }
    public string? SubLocation { get; set; }
    public string? RequisitionFilePath { get; set; }
    public string? ReceiptFilePath { get; set; }
    public List<IssueAssetItemDto> Items { get; set; } = new();
}

// ── ReturnAsset ───────────────────────────────────────────────────────────────
public class ReturnAssetItemRequest
{
    public int IssueAssetItemId { get; set; }
    public int AssetId { get; set; }
    public string? Remarks { get; set; }
}

public class CreateReturnAssetRequest
{
    public int EmploymentTypeId { get; set; }
    public int EmployeeId { get; set; }
    public int? HodEmployeeId { get; set; }
    public List<ReturnAssetItemRequest> Items { get; set; } = new();
}

public class ReturnAssetDto
{
    public int Id { get; set; }
    public DateTime ReturnedOn { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string? HodCpfNo { get; set; }
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public string? Location { get; set; }
    public string? SubLocation { get; set; }
    public string? ReturnReceiptFilePath { get; set; }
    public List<IssueAssetItemDto> Items { get; set; } = new();
}

public class PendingAssetDto
{
    public int IssueAssetItemId { get; set; }
    public int AssetId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string? BarcodeId { get; set; }
    public string? SapAssetId { get; set; }
    public DateTime IssuedOn { get; set; }
}
