using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Employee;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController(IEmployeeService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req, [FromQuery] int? employmentTypeId,
        [FromQuery] int? locationId, [FromQuery] int? subLocationId, [FromQuery] int? departmentId, [FromQuery] string? grade)
        => Ok(await svc.GetAllAsync(req, employmentTypeId, locationId, subLocationId, departmentId, grade));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q) => Ok(await svc.SearchAsync(q));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmployeeRequest req) => Ok(await svc.UpdateAsync(id, req));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));
}
