using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Asset;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/return-assets")]
[Authorize]
public class ReturnAssetsController(IReturnAssetService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req, [FromQuery] int? employmentTypeId, [FromQuery] int? employeeId)
        => Ok(await svc.GetAllAsync(req, employmentTypeId, employeeId));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReturnAssetRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPost("{id}/receipt")]
    public async Task<IActionResult> UploadReceipt(int id, IFormFile file)
        => Ok(await svc.UploadReceiptAsync(id, file));

    [HttpGet("{id}/print-receipt")]
    public async Task<IActionResult> PrintReceipt(int id) => Ok(await svc.GetPrintReceiptAsync(id));
}
