using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Reports;

namespace GailAMS.Application.Interfaces;

public interface IReportService
{
    Task<ApiResponse<List<UserReportRow>>> GetUsersAsync(UserReportFilter filter);
    Task<ApiResponse<List<EmployeeReportRow>>> GetEmployeesAsync(EmployeeReportFilter filter);
    Task<ApiResponse<List<AssetReportRow>>> GetAssetsAsync(AssetReportFilter filter);
    Task<ApiResponse<List<AssetTransferRow>>> GetAssetTransfersAsync(AssetTransferFilter filter);
    Task<ApiResponse<List<IssueAssetReportRow>>> GetIssueAssetsAsync(IssueAssetReportFilter filter);
    Task<ApiResponse<List<ConsumableReportRow>>> GetConsumablesAsync(ConsumableReportFilter filter);
    Task<ApiResponse<List<ConsumableIssueReportRow>>> GetConsumableIssuesAsync(ConsumableIssueReportFilter filter);
    Task<ApiResponse<List<ConsumableAvailabilityRow>>> GetConsumableAvailabilityAsync(ConsumableAvailabilityFilter filter);
    Task<ApiResponse<List<PmActivityReportRow>>> GetPmActivityAsync(PmActivityReportFilter filter);
    Task<ApiResponse<List<AmcWarrantyDueRow>>> GetAmcWarrantyDueAsync(AmcWarrantyFilter filter);
    Task<ApiResponse<List<BuybackReportRow>>> GetBuybackAsync(BuybackFilter filter);
    byte[] ExportToExcel<T>(List<T> rows, string sheetName);
}
