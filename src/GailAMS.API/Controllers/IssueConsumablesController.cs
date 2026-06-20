using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Consumable;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/issue-consumables")]
[Authorize]
public class IssueConsumablesController(IIssueConsumableService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req, [FromQuery] int? employmentTypeId, [FromQuery] int? employeeId)
        => Ok(await svc.GetAllAsync(req, employmentTypeId, employeeId));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIssueConsumableRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPost("{id}/requisition")]
    public async Task<IActionResult> UploadRequisition(int id, IFormFile file)
        => Ok(await svc.UploadRequisitionAsync(id, file));

    [HttpPost("{id}/receipt")]
    public async Task<IActionResult> UploadReceipt(int id, IFormFile file)
        => Ok(await svc.UploadReceiptAsync(id, file));
}
