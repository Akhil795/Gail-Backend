using GailAMS.Application.DTOs.Reports;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController(IReportService svc) : ControllerBase
{
    private IActionResult Respond<T>(GailAMS.Application.Common.ApiResponse<List<T>> result, bool export, string sheetName)
    {
        if (!export) return Ok(result);
        var bytes = svc.ExportToExcel(result.Data!, sheetName);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{sheetName}.xlsx");
    }

    [HttpGet("users")]
    public async Task<IActionResult> Users([FromQuery] UserReportFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetUsersAsync(f), export, "Users");

    [HttpGet("employees")]
    public async Task<IActionResult> Employees([FromQuery] EmployeeReportFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetEmployeesAsync(f), export, "Employees");

    [HttpGet("assets")]
    public async Task<IActionResult> Assets([FromQuery] AssetReportFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetAssetsAsync(f), export, "Assets");

    [HttpGet("asset-transfers")]
    public async Task<IActionResult> AssetTransfers([FromQuery] AssetTransferFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetAssetTransfersAsync(f), export, "Asset Transfers");

    [HttpGet("issue-assets")]
    public async Task<IActionResult> IssueAssets([FromQuery] IssueAssetReportFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetIssueAssetsAsync(f), export, "Issue Assets");

    [HttpGet("consumables")]
    public async Task<IActionResult> Consumables([FromQuery] ConsumableReportFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetConsumablesAsync(f), export, "Consumables");

    [HttpGet("consumable-issues")]
    public async Task<IActionResult> ConsumableIssues([FromQuery] ConsumableIssueReportFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetConsumableIssuesAsync(f), export, "Consumable Issues");

    [HttpGet("consumable-availability")]
    public async Task<IActionResult> ConsumableAvailability([FromQuery] ConsumableAvailabilityFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetConsumableAvailabilityAsync(f), export, "Consumable Availability");

    [HttpGet("pm-activity")]
    public async Task<IActionResult> PmActivity([FromQuery] PmActivityReportFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetPmActivityAsync(f), export, "PM Activity");

    [HttpGet("amc-warranty-due")]
    public async Task<IActionResult> AmcWarrantyDue([FromQuery] AmcWarrantyFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetAmcWarrantyDueAsync(f), export, "AMC Warranty Due");

    [HttpGet("buyback")]
    public async Task<IActionResult> Buyback([FromQuery] BuybackFilter f, [FromQuery] bool export = false)
        => Respond(await svc.GetBuybackAsync(f), export, "Buyback");
}
