using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController(IRoleService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req) => Ok(await svc.GetAllAsync(req));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpGet("dropdown")]
    public async Task<IActionResult> Dropdown() => Ok(await svc.GetDropdownAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRoleRequest req) => Ok(await svc.UpdateAsync(id, req));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));

    [HttpGet("{id}/permissions")]
    public async Task<IActionResult> GetPermissions(int id) => Ok(await svc.GetPermissionsAsync(id));

    [HttpPost("{id}/permissions")]
    public async Task<IActionResult> SetPermissions(int id, [FromBody] SetRolePermissionsRequest req) => Ok(await svc.SetPermissionsAsync(id, req));
}
