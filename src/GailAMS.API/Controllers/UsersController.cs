using GailAMS.Application.Common;
using GailAMS.Application.DTOs.Admin;
using GailAMS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GailAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IUserService svc) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedRequest req) => Ok(await svc.GetAllAsync(req));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await svc.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest req) => Ok(await svc.CreateAsync(req));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest req) => Ok(await svc.UpdateAsync(id, req));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await svc.DeleteAsync(id));

    [HttpPost("{id}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(int id) => Ok(await svc.ToggleStatusAsync(id));

    [HttpGet("{id}/password")]
    public async Task<IActionResult> GetPassword(int id) => Ok(await svc.GetPasswordAsync(id));
}
