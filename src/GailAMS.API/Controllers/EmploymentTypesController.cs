using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Employee;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/employment-types")]
[Authorize]
public class EmploymentTypesController(IEmploymentTypeService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req) => Ok(await svc.GetAllAsync(req));

    [HttpGet("dropdown")]
    public async Task<IActionResult> Dropdown() => Ok(await svc.GetDropdownAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmploymentTypeRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmploymentTypeRequest req) => Ok(await svc.UpdateAsync(id, req));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));
}
