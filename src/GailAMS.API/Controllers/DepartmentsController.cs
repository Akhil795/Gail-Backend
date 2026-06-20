using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController(IDepartmentService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req) => Ok(await svc.GetAllAsync(req));

    [HttpGet("dropdown")]
    public async Task<IActionResult> Dropdown() => Ok(await svc.GetDropdownAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateDepartmentRequest req) => Ok(await svc.UpdateAsync(id, req));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));
}
