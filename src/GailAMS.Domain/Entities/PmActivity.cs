namespace GailAMS.Domain.Entities;

public class PmActivity
{
    public int Id { get; set; }
    public int PreventiveMaintenanceId { get; set; }
    public int EmployeeId { get; set; }
    public string PmDoneBy { get; set; } = string.Empty;
    public string? PmReportFilePath { get; set; }
    public DateTime PmDoneDate { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public PreventiveMaintenance PreventiveMaintenance { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public User? CreatedByUser { get; set; }
}
