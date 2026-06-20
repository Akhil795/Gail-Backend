namespace GailAMS.Application.DTOs.Dashboard;

public class DashboardStatsDto
{
    public int TotalAssets { get; set; }
    public int TotalConsumables { get; set; }
    public int PreventiveMaintenance { get; set; }
    public int Buyback { get; set; }
    public int AvailableConsumables { get; set; }
    public int LowStockConsumables { get; set; }
    public int TotalUsers { get; set; }
    public int TotalEmployees { get; set; }
}
