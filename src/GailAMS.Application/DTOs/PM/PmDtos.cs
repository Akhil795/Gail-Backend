namespace GailAMS.Application.DTOs.PM;

// ── PreventiveMaintenance ─────────────────────────────────────────────────────
public class CreatePreventiveMaintenanceRequest
{
    public int AssetTypeId { get; set; }
    public int PmScheduleFrequencyMonths { get; set; }
}
public class UpdatePreventiveMaintenanceRequest : CreatePreventiveMaintenanceRequest { }

public class PreventiveMaintenanceDto
{
    public int Id { get; set; }
    public int AssetTypeId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ContractNo { get; set; } = string.Empty;
    public string? VendorName { get; set; }
    public DateOnly? WarrantyAmcStartDate { get; set; }
    public DateOnly? WarrantyAmcEndDate { get; set; }
    public int PmScheduleFrequencyMonths { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ── PmActivity ────────────────────────────────────────────────────────────────
public class CreatePmActivityRequest
{
    public int PreventiveMaintenanceId { get; set; }
    public int EmployeeId { get; set; }
    public string PmDoneBy { get; set; } = string.Empty;
    public DateTime? PmDoneDate { get; set; }
}

public class PmActivityDto
{
    public int Id { get; set; }
    public int PreventiveMaintenanceId { get; set; }
    public string AssetTypeName { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? CpfNo { get; set; }
    public string PmDoneBy { get; set; } = string.Empty;
    public string? PmReportFilePath { get; set; }
    public DateTime PmDoneDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
