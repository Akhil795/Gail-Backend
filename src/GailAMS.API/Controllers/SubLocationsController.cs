using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Location;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/sub-locations")]
[Authorize]
public class SubLocationsController(ISubLocationService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req, [FromQuery] int? locationId) => Ok(await svc.GetAllAsync(req, locationId));

    [HttpGet("dropdown")]
    public async Task<IActionResult> Dropdown([FromQuery] int? locationId) => Ok(await svc.GetDropdownAsync(locationId));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubLocationRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSubLocationRequest req) => Ok(await svc.UpdateAsync(id, req));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));
}
