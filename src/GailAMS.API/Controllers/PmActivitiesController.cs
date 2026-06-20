using GailAMS.Application.Common;
using GailAMS.Application.DTOs.PM;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/pm-activities")]
[Authorize]
public class PmActivitiesController(IPmActivityService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req, [FromQuery] int? employeeId, [FromQuery] int? pmId)
        => Ok(await svc.GetAllAsync(req, employeeId, pmId));

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreatePmActivityRequest req, IFormFile? report)
        => Ok(await svc.CreateAsync(req, report));

    [HttpGet("print/{employeeId}")]
    public async Task<IActionResult> Print(int employeeId) => Ok(await svc.GetPrintFormatAsync(employeeId));
}
